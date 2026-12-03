using UnityEngine;

// Teléfono para llamar al 911 durante el incendio
public class Telefono : MonoBehaviour, IInteractuable
{
    [SerializeField] AudioSource sonidoLlamada;
    bool llamado;

    public string TextoAyuda => llamado ? "" : "E / Clic - Llamar al 911";

    public void Interactuar()
    {
        var gm = GameManager.Instancia;
        if (llamado || gm.Estado != EstadoSimulacion.Incendio) return;
        llamado = true;
        if (sonidoLlamada) sonidoLlamada.Play();
        gm.RegistrarLlamada();
    }
}