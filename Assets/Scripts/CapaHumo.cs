using UnityEngine;

// Capa de humo que baja desde el techo. Dentro de ella: niebla y daño.
public class CapaHumo : MonoBehaviour
{
    [SerializeField] Transform volumenHumo;      // cubo oscuro semitransparente
    [SerializeField] Transform camaraJugador;
    [SerializeField] JugadorEscritorio jugador;
    [SerializeField] SaludJugador salud;

    [Header("Descenso")]
    [SerializeField] float alturaTecho = 3f;
    [SerializeField] float alturaMinima = 1.2f;
    [SerializeField] float retrasoInicial = 10f;
    [SerializeField] float segundosParaBajar = 80f;

    [Header("Efectos")]
    [SerializeField] float danioPorSegundo = 6f;
    [SerializeField] Color colorNiebla = new(0.12f, 0.12f, 0.12f);
    [SerializeField] float densidadNiebla = 0.25f;

    public float AlturaInferior { get; private set; }

    [Header("Puerta del cuarto del fuego")]
    [SerializeField] Puerta puertaFuego;
    [SerializeField] float factorPuertaCerrada = 0.4f;
    float progreso;

    Renderer rend;
    float tiempoDePie;
    bool nieblaOriginal;
    Color colorOriginal;
    float densidadOriginal;
    FogMode modoOriginal;

    void Start()
    {
        rend = volumenHumo.GetComponent<Renderer>();
        AlturaInferior = alturaTecho;
        nieblaOriginal = RenderSettings.fog;
        colorOriginal = RenderSettings.fogColor;
        densidadOriginal = RenderSettings.fogDensity;
        modoOriginal = RenderSettings.fogMode;
        ActualizarVolumen();
    }

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm.Estado != EstadoSimulacion.Incendio) { Niebla(false); return; }

        // El humo baja mientras el fuego principal siga activo
                bool puertaCerrada = puertaFuego && !puertaFuego.EstaAbierta;
        if (puertaCerrada)
        {
            if (!gm.Aciertos.Contains("Cerró la puerta del cuarto del incendio"))
                gm.MostrarMensaje("Cerraste la puerta: el humo avanzará más lento");
            gm.RegistrarAcierto("Cerró la puerta del cuarto del incendio");
        }

        if (!gm.Incendio.Apagado && gm.SegundosDesdeIncendio > retrasoInicial)
        {
            float factor = puertaCerrada ? factorPuertaCerrada : 1f;
            progreso = Mathf.Clamp01(progreso + Time.deltaTime / segundosParaBajar * factor);
            AlturaInferior = Mathf.Lerp(alturaTecho, alturaMinima, progreso);
        }
        ActualizarVolumen();

        // ¿La cabeza del jugador está dentro del edificio y dentro del humo?
        Vector3 c = camaraJugador.position;
        Vector3 p = volumenHumo.position, s = volumenHumo.localScale;
        bool dentroEdificio = Mathf.Abs(c.x - p.x) < s.x / 2f && Mathf.Abs(c.z - p.z) < s.z / 2f;
        bool hayHumo = AlturaInferior < alturaTecho - 0.05f;
        bool enHumo = dentroEdificio && hayHumo && c.y > AlturaInferior;

        Niebla(enHumo);

        if (enHumo)
        {
            salud.RecibirDanio(danioPorSegundo, "¡Estás respirando humo! Agáchate (mantén C)");
            tiempoDePie += Time.deltaTime;
            if (tiempoDePie > 3f) gm.RegistrarError("Permaneció de pie dentro del humo");
        }
        else if (dentroEdificio && jugador.Agachado && AlturaInferior < 1.8f)
        {
            gm.RegistrarAcierto("Se agachó para evitar el humo");
        }
    }

    void ActualizarVolumen()
    {
        float alto = alturaTecho - AlturaInferior;
        rend.enabled = alto > 0.05f;
        volumenHumo.localScale = new Vector3(volumenHumo.localScale.x, Mathf.Max(alto, 0.01f),
                                             volumenHumo.localScale.z);
        volumenHumo.position = new Vector3(volumenHumo.position.x, AlturaInferior + alto / 2f,
                                           volumenHumo.position.z);
    }

    void Niebla(bool activa)
    {
        if (activa)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = colorNiebla;
            RenderSettings.fogDensity = densidadNiebla;
        }
        else
        {
            RenderSettings.fog = nieblaOriginal;
            RenderSettings.fogMode = modoOriginal;
            RenderSettings.fogColor = colorOriginal;
            RenderSettings.fogDensity = densidadOriginal;
        }
    }
}