using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class JugadorEscritorio : MonoBehaviour
{
    [SerializeField] Transform camara;
    [SerializeField] float velocidad = 3f;
    [SerializeField] float multiplicadorCorrer = 1.7f;
    [SerializeField] float multiplicadorAgachado = 0.5f;
    [SerializeField] float sensibilidad = 0.1f;
    [SerializeField] float gravedad = -9.81f;

    [Header("Agacharse (tecla C)")]
    [SerializeField] float alturaDePie = 1.8f;
    [SerializeField] float alturaAgachado = 1.1f;
    [SerializeField] float ojosDePie = 1.65f;
    [SerializeField] float ojosAgachado = 0.95f;

    public bool Agachado { get; private set; }

    CharacterController cc;
    float pitch, velY;

    void Awake() => cc = GetComponent<CharacterController>();

    void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }

    void Update()
    {
        var gm = GameManager.Instancia;
        if (!gm.Comenzada || gm.Estado == EstadoSimulacion.Fin) return;

        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        if (kb.escapeKey.wasPressedThisFrame) BloquearCursor(false);
        if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            BloquearCursor(true);

        // Mirar
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 d = mouse.delta.ReadValue() * sensibilidad;
            transform.Rotate(0f, d.x, 0f);
            pitch = Mathf.Clamp(pitch - d.y, -80f, 80f);
            camara.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }

        // Agacharse (mantener C)
        Agachado = kb.cKey.isPressed;
        float altura = Agachado ? alturaAgachado : alturaDePie;
        cc.height = altura;
        cc.center = new Vector3(0f, altura / 2f, 0f);
        Vector3 pc = camara.localPosition;
        pc.y = Mathf.Lerp(pc.y, Agachado ? ojosAgachado : ojosDePie, 10f * Time.deltaTime);
        camara.localPosition = pc;

        // Caminar
        Vector2 m = Vector2.zero;
        if (kb.wKey.isPressed) m.y += 1;
        if (kb.sKey.isPressed) m.y -= 1;
        if (kb.dKey.isPressed) m.x += 1;
        if (kb.aKey.isPressed) m.x -= 1;

        Vector3 mov = (transform.forward * m.y + transform.right * m.x).normalized * velocidad;
        if (Agachado) mov *= multiplicadorAgachado;
        else if (kb.leftShiftKey.isPressed) mov *= multiplicadorCorrer;

        velY = cc.isGrounded ? -1f : velY + gravedad * Time.deltaTime;
        mov.y = velY;
        cc.Move(mov * Time.deltaTime);
    }
}