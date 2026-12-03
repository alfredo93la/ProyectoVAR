using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Muestra vida, tiempo restante y avisos durante la simulación
public class HUD : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] RectTransform barraVida;
    [SerializeField] Image imagenVida;
    [SerializeField] TMP_Text textoVida;
    [SerializeField] TMP_Text textoTiempo;
    [SerializeField] TMP_Text textoAviso;
    [SerializeField] SaludJugador salud;

    void Update()
    {
        var gm = GameManager.Instancia;
        bool mostrar = gm.Comenzada && gm.Estado != EstadoSimulacion.Fin;
        panel.SetActive(mostrar);
        if (!mostrar) return;

        // Vida
        float v = salud.Vida / salud.VidaMaxima;
        barraVida.localScale = new Vector3(v, 1f, 1f);
        imagenVida.color = v > 0.5f
            ? Color.Lerp(Color.yellow, Color.green, (v - 0.5f) * 2f)
            : Color.Lerp(Color.red, Color.yellow, v * 2f);
        textoVida.text = $"VIDA  {Mathf.CeilToInt(salud.Vida)}";

        // Tiempo (solo cuando ya empezó el incendio)
        if (gm.Estado == EstadoSimulacion.Incendio)
        {
            int r = Mathf.CeilToInt(Mathf.Max(0f, gm.TiempoRestante));
            textoTiempo.text = $"<size=50%>TIEMPO RESTANTE</size>\n{r / 60}:{r % 60:00}";
            textoTiempo.color = r <= 30 ? Color.red : Color.white;
        }
        else textoTiempo.text = "";

        // Avisos
                textoAviso.text = salud.Aviso != "" ? salud.Aviso : gm.Mensaje;
    }
}