using UnityEngine;

// Vida del jugador. El fuego (y luego el humo) le hacen daño.
public class SaludJugador : MonoBehaviour
{
    [SerializeField] float vidaMaxima = 100f;

    public float VidaMaxima => vidaMaxima;
    public float Vida { get; private set; }
    public string Aviso { get; private set; } = "";

    float danioAcumulado;
    string avisoPendiente = "";

    void Awake() => Vida = vidaMaxima;

    // porSegundo: cuánto daño hace en 1 segundo de exposición
    public void RecibirDanio(float porSegundo, string aviso)
    {
        danioAcumulado += porSegundo * Time.deltaTime;
        avisoPendiente = aviso;
    }

    void LateUpdate()
    {
        var gm = GameManager.Instancia;
        if (gm.Estado != EstadoSimulacion.Incendio)
        {
            danioAcumulado = 0f;
            Aviso = "";
            return;
        }

        Aviso = danioAcumulado > 0f ? avisoPendiente : "";
        Vida -= danioAcumulado;
        danioAcumulado = 0f;

        if (Vida <= 0f)
        {
            Vida = 0f;
            gm.PerderPorVida();
        }
    }
}