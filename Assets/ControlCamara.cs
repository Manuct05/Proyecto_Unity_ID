using UnityEngine;

/// <summary>
/// Controla el movimiento en primera persona y la rotación de la cámara del jugador.
/// Gestiona el desplazamiento mediante CharacterController respetando colisiones,
/// la orientación libre con el ratón, el bloqueo del cursor y la gravedad para bajar escaleras.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ControlCamara : MonoBehaviour
{
    [Header("Movimiento y Cámara")]
    [Tooltip("Velocidad de desplazamiento horizontal del jugador en metros por segundo")]
    public float velocidad = 4.5f;

    [Tooltip("Sensibilidad de giro de la cámara al mover el ratón")]
    public float sensibilidadRaton = 2f;

    [Tooltip("Aceleración gravitatoria aplicada al jugador en el eje vertical (m/s²)")]
    public float gravedad = -9.81f;

    /// <summary>Referencia al componente CharacterController encargado de mover al jugador sin atravesar paredes.</summary>
    private CharacterController controller;

    /// <summary>Ángulo acumulado de inclinación vertical (pitch) de la cámara en grados.</summary>
    private float rotacionX = 0f;

    /// <summary>Velocidad vertical actual acumulada por efecto de la gravedad.</summary>
    private float velocidadVertical = 0f;

    /// <summary>
    /// Obtiene la referencia al CharacterController y bloquea el cursor en el centro de la pantalla al iniciar.
    /// </summary>
    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Bloquea y oculta el puntero del ratón para permitir el giro continuo en primera persona
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>
    /// Actualiza en cada fotograma la orientación de la cámara con el ratón y el desplazamiento físico del jugador.
    /// </summary>
    void Update()
    {
        // Si el juego está pausado (menú de instrucciones, victoria o derrota), bloquea cualquier movimiento
        if (Time.timeScale == 0f) return;

        // 1. Rotación de la cámara con el ratón
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadRaton;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadRaton;

        // Invertimos el eje Y del ratón y limitamos el ángulo vertical entre -85° y 85°
        // para evitar que la cámara dé una vuelta completa sobre sí misma
        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -85f, 85f);

        transform.localRotation = Quaternion.Euler(rotacionX, transform.localEulerAngles.y + mouseX, 0f);

        // 2. Movimiento horizontal sobre el plano del suelo
        float moverX = Input.GetAxis("Horizontal");
        float moverZ = Input.GetAxis("Vertical");

        // Proyectamos el vector de avance en el plano XZ (y = 0) y lo normalizamos
        // para evitar que el jugador se mueva más rápido al caminar en diagonal
        Vector3 direccion = (transform.right * moverX + transform.forward * moverZ);
        direccion.y = 0f;
        direccion.Normalize();

        // 3. Aplicación de gravedad y contacto con el suelo
        // Mantiene un ligero empuje hacia abajo cuando toca el suelo para bajar escaleras o rampas sin dar saltos
        if (controller.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }
        velocidadVertical += gravedad * Time.deltaTime;

        // 4. Combinación de desplazamiento horizontal y caída vertical aplicados al CharacterController
        Vector3 movimientoFinal = (direccion * velocidad) + (Vector3.up * velocidadVertical);
        controller.Move(movimientoFinal * Time.deltaTime);
    }
}