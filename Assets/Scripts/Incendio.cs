using UnityEngine;

public class Incendio : MonoBehaviour
{
    [Header("Efectos")]
    [SerializeField] ParticleSystem chispas;
    [SerializeField] ParticleSystem fuego;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luzFuego;
    [SerializeField] AudioSource sonidoChispas;
    [SerializeField] AudioSource sonidoFuego;

    [Header("Crecimiento")]
    [SerializeField] float segundosHastaMaximo = 60f;
    [SerializeField] float escalaMinima = 0.3f;
    [SerializeField] float escalaMaxima = 2.5f;
    [SerializeField, Range(0f, 1f)] float limiteControlable = 0.4f;
    [SerializeField] float intensidadLuz = 4f;

    [Header("Daño al jugador")]
    [SerializeField] float danioPorSegundo = 25f;
    [SerializeField] float radioDanioMin = 1.0f;
    [SerializeField] float radioDanioMax = 2.3f;

    public bool Activo { get; private set; }
    public bool Apagado { get; private set; }
    public float Intensidad { get; private set; }
    public bool EsControlable => Activo && Intensidad <= limiteControlable;

    SaludJugador jugador;

    void Start()
    {
        jugador = FindFirstObjectByType<SaludJugador>();
        foreach (var ps in GetComponentsInChildren<ParticleSystem>())
        {
            var main = ps.main;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        if (luzFuego) luzFuego.enabled = false;
    }

    void Update()
    {
        if (!Activo) return;
        Intensidad = Mathf.Min(1f, Intensidad + Time.deltaTime / segundosHastaMaximo);
        AplicarIntensidad();
        DaniarJugador();
    }

    void AplicarIntensidad()
    {
        float escala = Mathf.Lerp(escalaMinima, escalaMaxima, Intensidad);
        fuego.transform.localScale = Vector3.one * escala;
        humo.transform.localScale  = Vector3.one * escala;
        if (luzFuego)
            luzFuego.intensity = intensidadLuz * (0.3f + Intensidad) * Random.Range(0.8f, 1.2f);
        if (sonidoFuego) sonidoFuego.volume = 0.3f + 0.7f * Intensidad;
    }

    void DaniarJugador()
    {
        if (!jugador) return;
        Vector3 a = jugador.transform.position;
        Vector3 b = transform.position;
        a.y = b.y = 0f;
        float radio = Mathf.Lerp(radioDanioMin, radioDanioMax, Intensidad);
        if (Vector3.Distance(a, b) < radio)
        {
            jugador.RecibirDanio(danioPorSegundo, "¡Estás demasiado cerca del fuego!");
            var gm = GameManager.Instancia;
            if (gm.Estado == EstadoSimulacion.Incendio)
                gm.RegistrarError("Se acercó demasiado al fuego");
        }
    }

    public void Iniciar(float intensidadInicial = 0.05f)
    {
        if (Activo || Apagado) return;
        Activo = true;
        Intensidad = intensidadInicial;
        AplicarIntensidad();
        if (chispas) chispas.Play();
        fuego.Play();
        humo.Play();
        if (sonidoChispas) sonidoChispas.Play();
        if (sonidoFuego) sonidoFuego.Play();
        if (luzFuego) luzFuego.enabled = true;
    }

    public void Extinguir(float cantidad)
    {
        if (!Activo) return;
        Intensidad -= cantidad;
        if (Intensidad <= 0f) Apagar();
    }

    void Apagar()
    {
        Activo = false;
        Apagado = true;
        Intensidad = 0f;
        fuego.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        humo.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if (luzFuego) luzFuego.enabled = false;
        if (sonidoFuego) sonidoFuego.Stop();
        Debug.Log("Incendio apagado");
    }
}