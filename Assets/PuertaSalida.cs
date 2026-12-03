using UnityEngine;
using TMPro;

/// <summary>
/// Controla la lógica de interacción, apertura y detección de escape de la puerta de salida.
/// Comprueba si el jugador ha reunido todas las piezas requeridas en GestorPartida,
/// muestra avisos contextuales en el HUD, anima la rotación de la puerta al abrirse
/// y detecta cuándo el jugador cruza el umbral para activar la pantalla de victoria.
/// </summary>
public class PuertaSalida : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Transform o pivote de la puerta física que rotará al desbloquearse")]
    public Transform puerta;

    [Tooltip("Referencia al GestorUI encargado de mostrar el panel de victoria al escapar")]
    public GestorUI gestorUI;

    [Tooltip("Componente TextMeshProUGUI que muestra los mensajes de interacción o requisitos al acercarse")]
    public TextMeshProUGUI textoInteraccion;

    [Header("Apertura")]
    [Tooltip("Ángulo en grados sobre el eje Y que girará la puerta al abrirse")]
    public float anguloApertura = 90f;

    [Tooltip("Velocidad de interpolación suave durante la animación de apertura")]
    public float velocidadApertura = 2f;

    /// <summary>Indica si el jugador se encuentra actualmente dentro del área de interacción de la puerta.</summary>
    private bool jugadorCerca = false;

    /// <summary>Indica si la puerta ya ha sido desbloqueada y activada para abrirse.</summary>
    private bool abierta = false;

    /// <summary>Bandera de seguridad para evitar que el evento de victoria se dispare múltiples veces.</summary>
    private bool victoriaActivada = false;

    /// <summary>Referencia al Transform del jugador mientras permanece dentro del trigger de la puerta.</summary>
    private Transform jugador;

    /// <summary>Rotación local inicial de la puerta en estado cerrado.</summary>
    private Quaternion rotacionCerrada;

    /// <summary>Rotación local objetivo de la puerta una vez abierta por completo.</summary>
    private Quaternion rotacionAbierta;

    /// <summary>Signo (+1 o -1) que registra en qué lado del plano de la puerta entró el jugador al acercarse.</summary>
    private float ladoInicial;

    /// <summary>
    /// Valida la referencia de la puerta, calcula sus rotaciones cerrada y abierta
    /// y oculta el mensaje de interacción al iniciar la escena.
    /// </summary>
    private void Start()
    {
        if (puerta == null)
        {
            Debug.LogError("No se ha asignado la puerta en " + name);
            enabled = false;
            return;
        }

        // Almacena la rotación de origen y calcula la rotación final aplicando el ángulo configurado
        rotacionCerrada = puerta.localRotation;
        rotacionAbierta = rotacionCerrada * Quaternion.Euler(0, anguloApertura, 0);

        if (textoInteraccion != null)
            textoInteraccion.gameObject.SetActive(false);
    }

    /// <summary>
    /// Gestiona la pulsación de la tecla [E] cuando el jugador está cerca, ejecuta la animación
    /// progresiva de apertura y comprueba si el jugador ha cruzado al exterior.
    /// </summary>
    private void Update()
    {
        // Detecta el intento de interacción mientras la puerta sigue cerrada
        if (jugadorCerca && !abierta && Input.GetKeyDown(KeyCode.E))
        {
            if (GestorPartida.Instance != null && GestorPartida.Instance.SalidaDesbloqueada)
            {
                abierta = true;
                OcultarMensaje();
                Debug.Log("¡Puerta abierta!");
            }
            else
            {
                if (textoInteraccion != null)
                {
                    textoInteraccion.text = "NECESITAS 10 PIEZAS PARA ESCAPAR";
                }
            }
        }

        // Interpola suavemente la rotación de la puerta hasta su posición abierta y evalúa el cruce
        if (abierta)
        {
            puerta.localRotation = Quaternion.Slerp(
                puerta.localRotation,
                rotacionAbierta,
                Time.deltaTime * velocidadApertura
            );
            ComprobarEscape();
        }
    }

    /// <summary>
    /// Detecta cuando el jugador entra en el área de la puerta, registra desde qué lado se aproxima
    /// y muestra en pantalla la indicación para interactuar.
    /// </summary>
    /// <param name="other">Collider que entra en el volumen trigger de la puerta.</param>
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        jugador = other.transform;
        jugadorCerca = true;

        // Calcula mediante producto escalar en qué lado del plano de la puerta se encuentra el jugador
        float lado = Vector3.Dot(
            jugador.position - puerta.position,
            transform.forward
        );

        ladoInicial = Mathf.Sign(lado);

        if (ladoInicial == 0)
            ladoInicial = 1;

        MostrarMensaje("PULSA [E] PARA ABRIR");
    }

    /// <summary>
    /// Detecta cuando el jugador abandona el área de interacción de la puerta y oculta el aviso en pantalla.
    /// </summary>
    /// <param name="other">Collider que sale del volumen trigger de la puerta.</param>
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        jugadorCerca = false;
        jugador = null;
        OcultarMensaje();
    }

    /// <summary>
    /// Actualiza el contenido del texto de interacción y lo hace visible en el HUD.
    /// </summary>
    /// <param name="mensaje">Texto informativo a mostrar al jugador.</param>
    private void MostrarMensaje(string mensaje)
    {
        if (textoInteraccion == null) return;
        textoInteraccion.text = mensaje;
        textoInteraccion.gameObject.SetActive(true);
    }

    /// <summary>
    /// Oculta el texto de interacción de la puerta en el HUD.
    /// </summary>
    private void OcultarMensaje()
    {
        if (textoInteraccion != null)
            textoInteraccion.gameObject.SetActive(false);
    }

    /// <summary>
    /// Comprueba si el jugador ha atravesado el umbral hacia el lado opuesto respecto a su posición
    /// inicial de entrada y, en caso afirmativo, dispara la pantalla de victoria.
    /// </summary>
    private void ComprobarEscape()
    {
        if (victoriaActivada || jugador == null) return;

        float ladoActual = Vector3.Dot(
            jugador.position - puerta.position,
            transform.forward
        );

        // Si el producto de signos es negativo con margen suficiente, el jugador ha cruzado la puerta
        if (ladoActual * ladoInicial < -0.2f)
        {
            victoriaActivada = true;

            if (gestorUI != null)
                gestorUI.MostrarVictoria();
            else
                Debug.LogError("No se ha asignado GestorUI.");
        }
    }
}