using UnityEngine;

/// <summary>
/// Gestor central de la partida implementado mediante el patrón Singleton.
/// Controla el progreso de recolección de piezas necesarias para desbloquear la puerta de salida
/// y permite reiniciar el estado del objetivo cuando el jugador es atrapado o comienza de nuevo.
/// </summary>
public class GestorPartida : MonoBehaviour
{
    /// <summary>Instancia única accesible globalmente desde cualquier script de la escena.</summary>
    public static GestorPartida Instance { get; private set; }

    [Header("Objetivo de la partida")]
    [Tooltip("Cantidad total de piezas coleccionables requeridas para abrir la puerta de salida")]
    public int piezasNecesarias = 10;

    [Tooltip("Número actual de piezas que el jugador ha recolectado durante la partida")]
    public int piezasRecogidas = 0;

    /// <summary>Devuelve el número actual de piezas recogidas por el jugador.</summary>
    public int PiezasRecogidas => piezasRecogidas;

    /// <summary>Indica si el jugador ya ha reunido todas las piezas necesarias para escapar.</summary>
    public bool SalidaDesbloqueada => piezasRecogidas >= piezasNecesarias;

    /// <summary>
    /// Inicializa la instancia Singleton al cargar el objeto, destruyendo cualquier duplicado en escena.
    /// </summary>
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Incrementa en uno el contador de piezas recolectadas y comprueba si se ha desbloqueado la salida.
    /// </summary>
    public void RecogerPieza()
    {
        // Evita sumar piezas adicionales si el objetivo principal ya se ha completado
        if (SalidaDesbloqueada) return;

        piezasRecogidas++;

        Debug.Log("Piezas recogidas: " + piezasRecogidas + "/" + piezasNecesarias);

        if (SalidaDesbloqueada)
        {
            Debug.Log("¡Has conseguido todas las piezas! La salida está desbloqueada.");
        }
    }

    /// <summary>
    /// Restablece a cero el contador de piezas recogidas al reiniciar la partida o ser capturado.
    /// </summary>
    public void ReiniciarPartida()
    {
        piezasRecogidas = 0;
        Debug.Log("¡Una entidad te ha atrapado! Has perdido todas las piezas.");
    }
}