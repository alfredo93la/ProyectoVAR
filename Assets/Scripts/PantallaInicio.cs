using UnityEngine;
using UnityEngine.InputSystem;

// Pantalla de bienvenida: muestra objetivo y controles antes de empezar
public class PantallaInicio : MonoBehaviour
{
    [SerializeField] string creditos = "Realidad Virtual y Aumentada · ESCOM";

    bool visible = true;
    GUIStyle titulo, subtitulo, encabezado, texto, boton, pie;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (!visible) return;
        var kb = Keyboard.current;
        if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
            Comenzar();
    }

    void Comenzar()
    {
        visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        GameManager.Instancia.ComenzarSimulacion();
    }

    void CrearEstilos()
    {
        titulo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 72, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(1f, 0.45f, 0.1f) }
        };
        subtitulo = new GUIStyle(titulo) { fontSize = 24, fontStyle = FontStyle.Normal,
            normal = { textColor = Color.white } };
        encabezado = new GUIStyle(GUI.skin.label)
            { fontSize = 22, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.4f, 1f, 0.5f) } };
        texto = new GUIStyle(GUI.skin.label)
            { fontSize = 19, wordWrap = true, normal = { textColor = Color.white } };
        boton = new GUIStyle(GUI.skin.button) { fontSize = 26, fontStyle = FontStyle.Bold };
        pie = new GUIStyle(subtitulo) { fontSize = 15, normal = { textColor = Color.gray } };
    }

    void OnGUI()
    {
        if (!visible) return;
        if (titulo == null) CrearEstilos();

        // Fondo oscuro
        GUI.color = new Color(0f, 0f, 0f, 0.9f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float w = 900, h = 720;
        GUILayout.BeginArea(new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h));

        GUILayout.Label("SALIDA", titulo);
        GUILayout.Label("Simulador de Incendios y Seguridad", subtitulo);
        GUILayout.Space(20);

        GUILayout.Label("SITUACIÓN", encabezado);
        GUILayout.Label("Estás trabajando en una oficina. En cualquier momento puede ocurrir " +
                        "un incendio provocado por un cortocircuito. Actúa como lo harías en la vida real.", texto);
        GUILayout.Space(10);

        GUILayout.Label("OBJETIVO", encabezado);
        GUILayout.Label("1. RECONOCER: identifica el fuego, el humo y las señales de emergencia.", texto);
        GUILayout.Label("2. ALERTAR: activa la alarma (botón rojo) y llama al 911 desde el teléfono.", texto);
        GUILayout.Label("3. DECIDIR: usa el extintor solo si el fuego es pequeño; si no, evacúa.", texto);
        GUILayout.Label("4. EVACUAR: sigue la ruta verde hasta el punto de reunión.", texto);
        GUILayout.Space(10);

        GUILayout.Label("CONTROLES", encabezado);
        GUILayout.Label("WASD: caminar  ·  Shift: correr  ·  Mouse: mirar  ·  E / Clic: interactuar  ·  C: agacharse", texto);
        GUILayout.Label("Extintor: clic derecho (1ª vez quita el seguro, mantener para disparar)  ·  Q: soltar", texto);
        GUILayout.Label("Esc: liberar el mouse", texto);

        GUILayout.FlexibleSpace();
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("COMENZAR", boton, GUILayout.Width(280), GUILayout.Height(60)))
            Comenzar();
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
        GUILayout.Label("o presiona Enter", pie);
        GUILayout.Space(10);
        GUILayout.Label(creditos, pie);

        GUILayout.EndArea();
    }
}