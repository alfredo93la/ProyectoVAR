using System.Collections;
using UnityEngine;

public class Alarma : MonoBehaviour, IInteractuable
{
    [SerializeField] AudioSource sirena;
    [SerializeField] Light[] lucesEmergencia;
    [SerializeField] float intervaloParpadeo = 0.4f;

    bool sonando;

    public string TextoAyuda => sonando ? "" : "E / Clic - Activar alarma";

    void Awake()
    {
        foreach (var l in lucesEmergencia) l.enabled = false;
    }

    public void Interactuar()
    {
        if (sonando) return;
        if (!GameManager.Instancia.RegistrarAlarma()) return; // aún no hay incendio
        sonando = true;
        if (sirena) sirena.Play();
        StartCoroutine(Parpadear());
    }

    IEnumerator Parpadear()
    {
        bool encendidas = false;
        while (sonando)
        {
            encendidas = !encendidas;
            foreach (var l in lucesEmergencia) l.enabled = encendidas;
            yield return new WaitForSeconds(intervaloParpadeo);
        }
    }
}