using System.Collections;
using UnityEngine;

// Secuencia del cortocircuito: parpadeo, apagón y luces de emergencia
public class Apagon : MonoBehaviour
{
    [Header("Luces")]
    [SerializeField] Light[] lucesOficina;
    [SerializeField] Light[] lucesEmergencia;

    [Header("Lámparas del techo (opcional)")]
    [SerializeField] Renderer[] lamparas;
    [SerializeField] Material materialLamparaApagada;

    [Header("Ambiente")]
    [SerializeField] Color ambienteApagado = new(0.04f, 0.04f, 0.06f);
    [SerializeField] float duracionParpadeo = 1.5f;
    [SerializeField] AudioSource sonidoApagon;
    [SerializeField] AudioSource ambienteOficina;

    void Start()
    {
        foreach (var l in lucesEmergencia) l.enabled = false;
    }

    public void Iniciar() => StartCoroutine(Secuencia());

    IEnumerator Secuencia()
    {
        // 1. Parpadeo
        float t = 0f;
        while (t < duracionParpadeo)
        {
            bool encendidas = Random.value > 0.5f;
            foreach (var l in lucesOficina) l.enabled = encendidas;
            float espera = Random.Range(0.05f, 0.2f);
            t += espera;
            yield return new WaitForSeconds(espera);
        }

        // 2. Se va la luz
        foreach (var l in lucesOficina) l.enabled = false;
        if (materialLamparaApagada)
            foreach (var r in lamparas) r.sharedMaterial = materialLamparaApagada;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambienteApagado;
        if (sonidoApagon) sonidoApagon.Play();
        if (ambienteOficina) ambienteOficina.Stop();

        // 3. Entran las luces de emergencia
        yield return new WaitForSeconds(0.8f);
        foreach (var l in lucesEmergencia) l.enabled = true;
    }
}