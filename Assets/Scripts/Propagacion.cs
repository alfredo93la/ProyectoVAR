using UnityEngine;

[System.Serializable]
public class FocoSecundario
{
    public Incendio foco;
    public float segundosDespues = 30f;   // tras iniciar el incendio principal
    [HideInInspector] public bool iniciado;
}

// Enciende nuevos focos de fuego con el tiempo, si el principal no se apagó
public class Propagacion : MonoBehaviour
{
    [SerializeField] FocoSecundario[] focos;

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm.Estado != EstadoSimulacion.Incendio) return;
        if (gm.Incendio.Apagado) return;   // se apagó a tiempo: ya no se propaga

        foreach (var f in focos)
        {
            if (f.iniciado || gm.SegundosDesdeIncendio < f.segundosDespues) continue;
            f.iniciado = true;
            f.foco.Iniciar();
            Debug.Log($"El fuego se propagó a {f.foco.name}");
        }
    }
}