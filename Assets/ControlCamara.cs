using UnityEngine;

public class ControlCamara : MonoBehaviour
{
    public float sensibilidad = 200f;
    public float velocidad = 5f;

    private float rotacionX = 0f;
    private float rotacionY = 0f;

    public float gravedad = -9.81f;
    private float velocidadVertical = 0f;
    private CharacterController controlador;

    void Start(){
        controlador = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Vector3 rotInicial = transform.localEulerAngles;
        rotacionX = rotInicial.x;
        rotacionY = rotInicial.y;
    }

    void Update()
    {
        // Girar con el ratón
        float mouseX = Input.GetAxis("Mouse X") * sensibilidad * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidad * Time.deltaTime;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -80f, 80f);
        rotacionY += mouseX;

        transform.localRotation = Quaternion.Euler(rotacionX, rotacionY, 0f);

        // Caminar con WASD sin volar hacia arriba/abajo
        Vector3 adelante = transform.forward;
        adelante.y = 0f;
        Vector3 derecha = transform.right;
        derecha.y = 0f;

        Vector3 movimiento = (derecha.normalized * Input.GetAxis("Horizontal")) + (adelante.normalized * Input.GetAxis("Vertical"));
        
        movimiento= Vector3.ClampMagnitude(movimiento, 1f);

        if(controlador.isGrounded && velocidadVertical < 0){
            velocidadVertical = -2f; 
        }
        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controlador.Move(movimiento * velocidad * Time.deltaTime);

        // Pulsar Escape para volver a ver el puntero del ratón
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}