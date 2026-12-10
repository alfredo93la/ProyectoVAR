using UnityEngine;

[System.Serializable]
public class FocoSecundario
{
    public Incendio foco;
    public float segundosDespues = 30f;   // tras iniciar el incendio principal
    [Range(0f, 1f)] public float intensidadInicial = 0.3f;   // nace ya grande, no como chispa aislada
    [HideInInspector] public bool iniciado;
}

public class Propagacion : MonoBehaviour
{
    [SerializeField] FocoSecundario[] focos;

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm.Estado != EstadoSimulacion.Incendio) return;
        if (gm.Incendio.Apagado) return;

        foreach (var f in focos)
        {
            if (f.iniciado || gm.SegundosDesdeIncendio < f.segundosDespues) continue;
            f.iniciado = true;
            f.foco.Iniciar(f.intensidadInicial);
            Debug.Log($"El fuego se propagó a {f.foco.name}");
        }
    }
}