using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ControlCamara : MonoBehaviour
{
    [Header("Movimiento y Cámara")]
    public float velocidad = 4.5f;
    public float sensibilidadRaton = 2f;
    public float gravedad = -9.81f;

    private CharacterController controller;
    private float rotacionX = 0f;
    private float velocidadVertical = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Si el juego está pausado (Victoria o Derrota), bloquea el movimiento
        if (Time.timeScale == 0f) return;

        // Rotación con el ratón
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadRaton;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadRaton;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -85f, 85f);

        transform.localRotation = Quaternion.Euler(rotacionX, transform.localEulerAngles.y + mouseX, 0f);

        // Movimiento horizontal respetando paredes
        float moverX = Input.GetAxis("Horizontal");
        float moverZ = Input.GetAxis("Vertical");

        Vector3 direccion = (transform.right * moverX + transform.forward * moverZ);
        direccion.y = 0f;
        direccion.Normalize();

        // Gravedad para bajar escaleras o rampas del edificio
        if (controller.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }
        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimientoFinal = (direccion * velocidad) + (Vector3.up * velocidadVertical);
        controller.Move(movimientoFinal * Time.deltaTime);
    }
}