using UnityEngine;

// Zona invisible cerca del fuego: si el jugador pasa mientras hay incendio, es error
public class ZonaPeligro : MonoBehaviour
{
    [SerializeField] string mensaje = "Evacuó por la salida cercana al incendio";

    void OnTriggerEnter(Collider other)
    {
        if (!other.GetComponent<CharacterController>()) return;
        var gm = GameManager.Instancia;
        if (gm.Estado != EstadoSimulacion.Incendio || gm.Incendio.Apagado) return;
        gm.PasoPorZonaPeligro = true;
        gm.RegistrarError(mensaje);
    }
}