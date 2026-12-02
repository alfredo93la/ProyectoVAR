using UnityEngine;

public class PuntoReunion : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.GetComponent<CharacterController>()) return;
        GameManager.Instancia.TerminarSimulacion();
    }
}