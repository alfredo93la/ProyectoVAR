using UnityEngine;

public class Puerta : MonoBehaviour, IInteractuable
{
    [SerializeField] float anguloAbierta = 90f;
    [SerializeField] float velocidad = 3f;

    public bool EstaAbierta { get; private set; }
    public string TextoAyuda => EstaAbierta ? "E / Clic - Cerrar puerta" : "E / Clic - Abrir puerta";

    Quaternion rotCerrada, rotAbierta;

    void Awake()
    {
        rotCerrada = transform.localRotation;
        rotAbierta = rotCerrada * Quaternion.Euler(0f, anguloAbierta, 0f);
    }

    public void Interactuar() => EstaAbierta = !EstaAbierta;

    void Update()
    {
        Quaternion objetivo = EstaAbierta ? rotAbierta : rotCerrada;
        transform.localRotation = Quaternion.Slerp(
            transform.localRotation, objetivo, Time.deltaTime * velocidad);
    }
}