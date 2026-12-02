using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class JugadorEscritorio : MonoBehaviour
{
    [SerializeField] Transform camara;
    [SerializeField] float velocidad = 3f;
    [SerializeField] float multiplicadorCorrer = 1.7f;
    [SerializeField] float sensibilidad = 0.1f;
    [SerializeField] float gravedad = -9.81f;

    CharacterController cc;
    float pitch, velY;

    void Awake() => cc = GetComponent<CharacterController>();

    void Start() => BloquearCursor(true);

    void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }

    void Update()
    {
        if (GameManager.Instancia.Estado == EstadoSimulacion.Fin) return;
        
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

        // Caminar
        Vector2 m = Vector2.zero;
        if (kb.wKey.isPressed) m.y += 1;
        if (kb.sKey.isPressed) m.y -= 1;
        if (kb.dKey.isPressed) m.x += 1;
        if (kb.aKey.isPressed) m.x -= 1;

        Vector3 mov = (transform.forward * m.y + transform.right * m.x).normalized * velocidad;
        if (kb.leftShiftKey.isPressed) mov *= multiplicadorCorrer;

        velY = cc.isGrounded ? -1f : velY + gravedad * Time.deltaTime;
        mov.y = velY;
        cc.Move(mov * Time.deltaTime);
    }
}