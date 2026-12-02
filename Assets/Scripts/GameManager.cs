using System.Collections.Generic;
using UnityEngine;

public enum EstadoSimulacion { Inicio, Incendio, Fin }

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [SerializeField] float segundosAntesDelIncendio = 10f;
    [SerializeField] float tiempoLimite = 180f;
    [SerializeField] Incendio incendio;

    public EstadoSimulacion Estado { get; private set; } = EstadoSimulacion.Inicio;
    public Incendio Incendio => incendio;

    public bool AlarmaActivada { get; private set; }
    public float TiempoAlarma { get; private set; }
    public bool PasoPorZonaPeligro { get; set; }
    public bool LlegoAlPunto { get; private set; }
    public float TiempoEvacuacion { get; private set; }

    public readonly List<string> Aciertos = new();
    public readonly List<string> Errores = new();

    float tiempoInicioIncendio;

    public float SegundosDesdeIncendio =>
        Estado == EstadoSimulacion.Inicio ? 0f : Time.time - tiempoInicioIncendio;

    void Awake() => Instancia = this;

        public bool Comenzada { get; private set; }

    public void ComenzarSimulacion()
    {
        if (Comenzada) return;
        Comenzada = true;
        Invoke(nameof(IniciarIncendio), segundosAntesDelIncendio);
    }

    void Update()
    {
        if (Estado == EstadoSimulacion.Incendio && SegundosDesdeIncendio > tiempoLimite)
        {
            RegistrarError("No llegó al punto de reunión a tiempo");
            Terminar(false);
        }
    }

    void IniciarIncendio()
    {
        Estado = EstadoSimulacion.Incendio;
        tiempoInicioIncendio = Time.time;
        incendio.Iniciar();
        Debug.Log("Cortocircuito: inicia el incendio");
    }

    public bool RegistrarAlarma()
    {
        if (AlarmaActivada || Estado != EstadoSimulacion.Incendio) return false;
        AlarmaActivada = true;
        TiempoAlarma = SegundosDesdeIncendio;
        Debug.Log($"Alarma activada a los {TiempoAlarma:F1} s");
        return true;
    }

    // La llama el PuntoReunion
    public void TerminarSimulacion()
    {
        if (Estado != EstadoSimulacion.Incendio) return;
        if (!PasoPorZonaPeligro) RegistrarAcierto("Evacuó por la ruta segura");
        Terminar(true);
    }

    void Terminar(bool llego)
    {
        Estado = EstadoSimulacion.Fin;
        LlegoAlPunto = llego;
        TiempoEvacuacion = SegundosDesdeIncendio;
        Debug.Log(llego ? $"Llegó al punto de reunión a los {TiempoEvacuacion:F1} s"
                        : "Simulación terminada por tiempo");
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