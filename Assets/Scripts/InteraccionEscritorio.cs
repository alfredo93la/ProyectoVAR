using UnityEngine;
using UnityEngine.InputSystem;

// Va en la cámara del jugador: detecta a qué apuntas y maneja el extintor
public class InteraccionEscritorio : MonoBehaviour
{
    [SerializeField] float alcance = 3f;
    [SerializeField] Transform puntoSosten;

    Extintor extintorEnMano;
    string ayuda = "";
    GUIStyle estilo;

    void Update()
    {
        if (!GameManager.Instancia.Comenzada || GameManager.Instancia.Estado == EstadoSimulacion.Fin) return;
        
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        IInteractuable apuntado = null;
        Extintor extintorApuntado = null;
        ayuda = "";

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit,
                            alcance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            extintorApuntado = hit.collider.GetComponentInParent<Extintor>();
            apuntado = hit.collider.GetComponentInParent<IInteractuable>();

            if (extintorApuntado && !extintorEnMano) ayuda = "E / Clic - Tomar extintor";
            else if (apuntado != null) ayuda = apuntado.TextoAyuda;
        }

        if (kb.eKey.wasPressedThisFrame || mouse.leftButton.wasPressedThisFrame)
        {
            if (extintorApuntado && !extintorEnMano)
            {
                extintorEnMano = extintorApuntado;
                extintorEnMano.Agarrar(puntoSosten, transform);
            }
            else apuntado?.Interactuar();
        }

        if (extintorEnMano)
        {
            if (kb.qKey.wasPressedThisFrame)
            {
                extintorEnMano.Soltar();
                extintorEnMano = null;
            }
            else if (mouse.rightButton.wasPressedThisFrame) extintorEnMano.PresionarGatillo();
            else if (mouse.rightButton.wasReleasedThisFrame) extintorEnMano.SoltarGatillo();
        }
    }

    void OnGUI()
    {
        if (!GameManager.Instancia.Comenzada || GameManager.Instancia.Estado == EstadoSimulacion.Fin) return;
        
        estilo ??= new GUIStyle(GUI.skin.label)
        {
            fontSize = 22, alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white }
        };

        float cx = Screen.width / 2f, cy = Screen.height / 2f;
        GUI.Label(new Rect(cx - 15, cy - 15, 30, 30), "+", estilo);

        if (ayuda != "")
            GUI.Label(new Rect(cx - 250, cy + 30, 500, 30), ayuda, estilo);

        if (extintorEnMano)
            GUI.Label(new Rect(cx - 400, Screen.height - 60, 800, 30),
                extintorEnMano.SeguroRetirado
                    ? "Mantén clic derecho para disparar  ·  Q para soltar"
                    : "Clic derecho para quitar el seguro  ·  Q para soltar", estilo);
    }
}