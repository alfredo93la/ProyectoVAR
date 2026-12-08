using System.Collections.Generic;
using UnityEngine;

public enum EstadoSimulacion { Inicio, Incendio, Fin }
public enum MotivoFin { Ninguno, Evacuo, SinTiempo, SinVida }

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [SerializeField] float segundosAntesDelIncendio = 10f;
    [SerializeField] float tiempoLimite = 120f;
    [SerializeField] Incendio incendio;
    [SerializeField] Apagon apagon;
    
    [Header("Sonidos de final")]
    [SerializeField] AudioSource sonidoVictoria;
    [SerializeField] AudioSource sonidoGameOver;
    [SerializeField] bool silenciarAlTerminar = true;

    public EstadoSimulacion Estado { get; private set; } = EstadoSimulacion.Inicio;
    public MotivoFin Motivo { get; private set; } = MotivoFin.Ninguno;
    public Incendio Incendio => incendio;
    public bool Comenzada { get; private set; }

    public bool AlarmaActivada { get; private set; }
    public float TiempoAlarma { get; private set; }
    public bool LlamoEmergencias { get; private set; }

    string mensaje = "";
    float finMensaje;
    public string Mensaje => Time.time < finMensaje ? mensaje : "";

    public void MostrarMensaje(string m, float segundos = 3f)
    {
        mensaje = m;
        finMensaje = Time.time + segundos;
    }

    public void RegistrarLlamada()
    {
        if (LlamoEmergencias || Estado != EstadoSimulacion.Incendio) return;
        LlamoEmergencias = true;
        RegistrarAcierto("Llamó al 911 para pedir ayuda");
        MostrarMensaje("Llamaste al 911: los bomberos van en camino");
    }
    public bool PasoPorZonaPeligro { get; set; }
    public bool LlegoAlPunto => Motivo == MotivoFin.Evacuo;
    public float TiempoEvacuacion { get; private set; }

    public float TiempoLimite => tiempoLimite;
    public float TiempoRestante => tiempoLimite - SegundosDesdeIncendio;

    public readonly List<string> Aciertos = new();
    public readonly List<string> Errores = new();

    float tiempoInicioIncendio;

    public float SegundosDesdeIncendio =>
        Estado == EstadoSimulacion.Inicio ? 0f : Time.time - tiempoInicioIncendio;

    void Awake() => Instancia = this;

    public void ComenzarSimulacion()
    {
        if (Comenzada) return;
        Comenzada = true;
        Invoke(nameof(IniciarIncendio), segundosAntesDelIncendio);
    }

    void Update()
    {
        if (Estado == EstadoSimulacion.Incendio && TiempoRestante <= 0f)
        {
            RegistrarError("Se terminó el tiempo antes de llegar al punto de reunión");
            Terminar(MotivoFin.SinTiempo);
        }
    }

    void IniciarIncendio()
    {
        Estado = EstadoSimulacion.Incendio;
        tiempoInicioIncendio = Time.time;
        incendio.Iniciar();
        if (apagon) apagon.Iniciar();
        Debug.Log("Cortocircuito: inicia el incendio");
    }

    public bool RegistrarAlarma()
    {
        if (AlarmaActivada || Estado != EstadoSimulacion.Incendio) return false;
        AlarmaActivada = true;
        TiempoAlarma = SegundosDesdeIncendio;
        Debug.Log($"Alarma activada a los {TiempoAlarma:F1} s");
        MostrarMensaje("¡Alarma activada!");
        return true;
    }

    // La llama el PuntoReunion
    public void TerminarSimulacion()
    {
        if (Estado != EstadoSimulacion.Incendio) return;
        if (!PasoPorZonaPeligro) RegistrarAcierto("Evacuó por la ruta segura");
        Terminar(MotivoFin.Evacuo);
    }

    // La llama SaludJugador cuando la vida llega a 0
    public void PerderPorVida()
    {
        if (Estado != EstadoSimulacion.Incendio) return;
        RegistrarError("Perdió toda la vida por exposición al fuego y al humo");
        Terminar(MotivoFin.SinVida);
    }

        void Terminar(MotivoFin motivo)
    {
        Estado = EstadoSimulacion.Fin;
        Motivo = motivo;
        TiempoEvacuacion = SegundosDesdeIncendio;
        Debug.Log($"Fin de la simulación: {motivo} a los {TiempoEvacuacion:F1} s");

        // Apagar sirena, fuego, extintor, etc.
        if (silenciarAlTerminar)
            foreach (var a in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
                if (a != sonidoVictoria && a != sonidoGameOver) a.Stop();

        // Sonido según el resultado
        AudioSource sonido = motivo == MotivoFin.Evacuo ? sonidoVictoria : sonidoGameOver;
        if (sonido) sonido.Play();
    }

    public void RegistrarAcierto(string m)
    {
        if (Aciertos.Contains(m)) return;
        Aciertos.Add(m);
        Debug.Log("✔ " + m);
    }

    public void RegistrarError(string m)
    {
        if (Errores.Contains(m)) return;
        Errores.Add(m);
        Debug.Log("✘ " + m);
    }
}