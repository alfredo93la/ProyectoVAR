using UnityEngine;

public class Extintor : MonoBehaviour
{
    [Header("Partes")]
    [SerializeField] GameObject seguro;
    [SerializeField] Transform boquilla;
    [SerializeField] ParticleSystem polvo;
    [SerializeField] AudioSource sonidoDisparo;

    [Header("Funcionamiento")]
    [SerializeField] float alcance = 4f;
    [SerializeField] float cargaSegundos = 12f;
    [SerializeField] float potencia = 0.08f;
    [SerializeField] float alturaBase = 0.4f;
    [SerializeField] float distanciaMinima = 1.2f;
    [SerializeField] float velocidadBarrido = 25f;

    public bool SeguroRetirado { get; private set; }

    Rigidbody rb;
    Collider[] colliders;
    Transform camaraApuntado;
    bool disparando;
    float cargaRestante, barrido;
    Vector3 direccionAnterior;

    GameManager GM => GameManager.Instancia;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>(true);
        cargaRestante = cargaSegundos;

        var cuerpoJugador = FindFirstObjectByType<CharacterController>();
        if (cuerpoJugador)
            foreach (var c in colliders) Physics.IgnoreCollision(c, cuerpoJugador);
    }

    public void Agarrar(Transform punto, Transform camara)
    {
        camaraApuntado = camara;
        rb.isKinematic = true;
        foreach (var c in colliders) c.enabled = false;
        transform.SetParent(punto, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Soltar()
    {
        Detener();
        transform.SetParent(null, true);
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        boquilla.localRotation = Quaternion.identity;
        foreach (var c in colliders) c.enabled = true;
        rb.isKinematic = false;
        camaraApuntado = null;
    }

    void QuitarSeguro()
    {
        if (SeguroRetirado) return;
        SeguroRetirado = true;
        if (seguro) seguro.SetActive(false);
        GM.RegistrarAcierto("PASS - Retiró el seguro");
    }

    public void PresionarGatillo()
    {
        if (!SeguroRetirado) { QuitarSeguro(); return; }   // 1er clic = quitar seguro
        if (cargaRestante <= 0f) { Debug.Log("Extintor vacío"); return; }
        disparando = true;
        direccionAnterior = boquilla.forward;
        polvo.Play();
        if (sonidoDisparo) sonidoDisparo.Play();
        GM.RegistrarAcierto("PASS - Apretó la manija");
    }

    public void SoltarGatillo() => Detener();

    void Detener()
    {
        disparando = false;
        polvo.Stop();
        if (sonidoDisparo) sonidoDisparo.Stop();
    }

    void Update()
    {
        if (camaraApuntado) ApuntarConCamara();
        if (!disparando) return;

        cargaRestante -= Time.deltaTime;
        if (cargaRestante <= 0f) { Detener(); Debug.Log("Extintor vacío"); return; }

        Vector3 dir = boquilla.forward;
        float angulo = Vector3.Angle(Vector3.ProjectOnPlane(direccionAnterior, Vector3.up),
                                     Vector3.ProjectOnPlane(dir, Vector3.up));
        barrido = Mathf.Lerp(barrido, angulo / Time.deltaTime, 5f * Time.deltaTime);
        direccionAnterior = dir;
        bool barriendo = barrido > velocidadBarrido;

        Incendio incendio = GM.Incendio;
        if (!incendio.Activo) return;

        if (!Physics.Raycast(boquilla.position, dir, out RaycastHit hit, alcance,
                             Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide)) return;
        if (hit.collider.GetComponentInParent<Incendio>() != incendio) return;

        float efectividad = 1f;
        if (!incendio.EsControlable)
        {
            efectividad *= 0.2f;
            GM.RegistrarError("Intentó apagar un fuego fuera de control en lugar de evacuar");
        }

        if (Vector3.Distance(transform.position, incendio.transform.position) < distanciaMinima)
            GM.RegistrarError("Se acercó demasiado al fuego");

        if (hit.point.y <= incendio.transform.position.y + alturaBase)
            GM.RegistrarAcierto("PASS - Apuntó a la base del fuego");
        else
        {
            efectividad *= 0.3f;
            GM.RegistrarError("Apuntó a las llamas y no a la base");
        }

        if (barriendo)
        {
            efectividad *= 1.5f;
            GM.RegistrarAcierto("PASS - Barrió de lado a lado");
        }

        incendio.Extinguir(potencia * efectividad * Time.deltaTime);
        if (incendio.Apagado) GM.RegistrarAcierto("Apagó el incendio");
    }

    void ApuntarConCamara()
    {
        Vector3 objetivo = camaraApuntado.position + camaraApuntado.forward * alcance;
        if (Physics.Raycast(camaraApuntado.position, camaraApuntado.forward, out RaycastHit hit,
                            alcance + 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            objetivo = hit.point;
        boquilla.rotation = Quaternion.LookRotation(objetivo - boquilla.position);
    }
}