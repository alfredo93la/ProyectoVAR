using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Evaluacion : MonoBehaviour
{
    int alarma, decisiones, extintor, evacuacion, tiempo, total;
    bool calculado;
    string recomendaciones;
    GUIStyle titulo, centro, texto;

    GameManager GM => GameManager.Instancia;

    bool Error(string m) => GM.Errores.Contains(m);
    bool Acierto(string m) => GM.Aciertos.Contains(m);

    void Update()
    {
        if (GM.Estado != EstadoSimulacion.Fin) return;
        if (!calculado) { Calcular(); calculado = true; }

        var kb = Keyboard.current;
        if (kb != null && kb.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Calcular()
    {
        // 1. Reconocer incendio y activar alarma (20)
        if (!GM.AlarmaActivada) alarma = 0;
        else if (GM.TiempoAlarma <= 20f) alarma = 14;
        else if (GM.TiempoAlarma <= 40f) alarma = 9;
        else alarma = 4;
        if (GM.LlamoEmergencias) alarma += 6;

        // 2. Decisiones seguras (25)
        decisiones = 20;
        if (Acierto("Cerró la puerta del cuarto del incendio")) decisiones += 5;
        if (Error("Intentó apagar un fuego fuera de control en lugar de evacuar")) decisiones -= 15;
        if (Error("Se acercó demasiado al fuego")) decisiones -= 10;
        if (Error("Permaneció de pie dentro del humo")) decisiones -= 5;
        if (GM.Motivo == MotivoFin.SinVida) decisiones = 0;
        decisiones = Mathf.Max(0, decisiones);

        // 3. Uso del extintor, si procede (25)
        bool usoExtintor = Acierto("PASS - Apretó la manija");
        if (!usoExtintor) extintor = GM.LlegoAlPunto ? 25 : 0;
        else
        {
            extintor = 5;
            if (Acierto("PASS - Retiró el seguro")) extintor += 5;
            if (Acierto("PASS - Apuntó a la base del fuego")) extintor += 5;
            if (Acierto("PASS - Barrió de lado a lado")) extintor += 5;
            if (Acierto("Apagó el incendio")) extintor += 5;
        }

        // 4. Evacuar por ruta segura (20)
        if (!GM.LlegoAlPunto) evacuacion = 0;
        else evacuacion = GM.PasoPorZonaPeligro ? 5 : 20;

        // 5. Tiempo de respuesta (10)
        if (!GM.LlegoAlPunto) tiempo = 0;
        else if (GM.TiempoEvacuacion <= 60f) tiempo = 10;
        else if (GM.TiempoEvacuacion <= 90f) tiempo = 6;
        else if (GM.TiempoEvacuacion <= 120f) tiempo = 3;
        else tiempo = 0;

        total = alarma + decisiones + extintor + evacuacion + tiempo;

        var sb = new StringBuilder();
        if (!GM.AlarmaActivada) sb.AppendLine("• Activa la alarma en cuanto detectes el fuego.");
        else if (GM.TiempoAlarma > 20f) sb.AppendLine("• Activa la alarma lo antes posible; cada segundo cuenta.");
        if (!GM.LlamoEmergencias)
            sb.AppendLine("• Llama al 911 para reportar el incendio y pedir ayuda.");
        if (!GM.Aciertos.Contains("Cerró la puerta del cuarto del incendio"))
            sb.AppendLine("• Cierra la puerta del lugar del incendio para frenar el humo.");
        if (Error("Intentó apagar un fuego fuera de control en lugar de evacuar"))
            sb.AppendLine("• Si el fuego ya es grande, no lo combatas: evacúa de inmediato.");
        if (Error("Se acercó demasiado al fuego"))
            sb.AppendLine("• No te acerques al fuego; si usas el extintor, mantén entre 2 y 3 m de distancia.");
        if (Error("Permaneció de pie dentro del humo"))
            sb.AppendLine("• Si hay humo, agáchate: el aire limpio está cerca del piso.");
        if (Error("Apuntó a las llamas y no a la base"))
            sb.AppendLine("• Apunta siempre a la base del fuego, no a las llamas.");
        if (usoExtintor && !Acierto("PASS - Barrió de lado a lado"))
            sb.AppendLine("• Barre de lado a lado para cubrir toda la base del fuego.");
        if (GM.PasoPorZonaPeligro)
            sb.AppendLine("• Evacúa por la ruta señalizada, lejos del origen del incendio.");
        if (GM.Motivo == MotivoFin.SinVida)
            sb.AppendLine("• Mantente lejos del fuego y del humo; tu vida es lo primero.");
        if (!GM.LlegoAlPunto)
            sb.AppendLine("• Dirígete al punto de reunión siguiendo la ruta de evacuación.");
        else if (GM.TiempoEvacuacion > 60f)
            sb.AppendLine("• Intenta llegar al punto de reunión en menos de un minuto.");
        recomendaciones = sb.Length > 0 ? sb.ToString() : "¡Excelente! Seguiste correctamente el protocolo.";
        if (Acierto("Se agachó para evitar el humo"))
            recomendaciones += "\n✔ Bien hecho: te agachaste para evitar el humo.";
    }

    void OnGUI()
    {
        if (!calculado) return;

        titulo ??= new GUIStyle(GUI.skin.label)
        {
            fontSize = 30,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white }
        };
        centro ??= new GUIStyle(titulo) { fontSize = 48 };
        texto ??= new GUIStyle(GUI.skin.label)
        { fontSize = 20, wordWrap = true, normal = { textColor = Color.white } };

        float w = 780, h = 660;
        Rect r = new((Screen.width - w) / 2, (Screen.height - h) / 2, w, h);
        GUI.color = new Color(0, 0, 0, 0.85f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUILayout.BeginArea(new Rect(r.x + 30, r.y + 20, w - 60, h - 40));
        GUILayout.Label("RESULTADOS DE LA SIMULACIÓN", titulo);
        string resultado = GM.Motivo switch
        {
            MotivoFin.Evacuo => "¡Lograste evacuar!",
            MotivoFin.SinTiempo => "Se terminó el tiempo",
            MotivoFin.SinVida => "No sobreviviste al incendio",
            _ => ""
        };
        texto.alignment = TextAnchor.MiddleCenter;
        GUILayout.Label(resultado, texto);
        texto.alignment = TextAnchor.UpperLeft;
        centro.normal.textColor = total >= 80 ? Color.green : total >= 60 ? Color.yellow : Color.red;
        GUILayout.Label($"{total} / 100", centro);
        GUILayout.Space(10);

        Fila("Reconocer incendio y alertar (alarma + 911)", alarma, 20);
        Fila("Tomar decisiones seguras", decisiones, 25);
        Fila("Uso del extintor (si procede)", extintor, 25);
        Fila("Evacuar por ruta segura", evacuacion, 20);
        Fila("Tiempo de respuesta", tiempo, 10);

        GUILayout.Space(8);
        GUILayout.Label(GM.LlegoAlPunto
            ? $"Tiempo de evacuación: {GM.TiempoEvacuacion:F0} s"
            : "No llegó al punto de reunión", texto);

        GUILayout.Space(10);
        GUILayout.Label("Recomendaciones:", texto);
        GUILayout.Label(recomendaciones, texto);

        GUILayout.FlexibleSpace();
        GUILayout.Label("Presiona R para reiniciar", titulo);
        GUILayout.EndArea();
    }

    void Fila(string nombre, int pts, int max)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(nombre, texto);
        GUILayout.FlexibleSpace();
        GUILayout.Label($"{pts} / {max}", texto, GUILayout.Width(90));
        GUILayout.EndHorizontal();
    }
}