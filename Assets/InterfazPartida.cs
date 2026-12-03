using UnityEngine;
using TMPro;

/// <summary>
/// Controla la interfaz de usuario (HUD) visible durante la partida.
/// Actualiza en tiempo real el marcador en pantalla con el progreso de piezas recolectadas
/// respecto al total necesario para desbloquear la salida.
/// </summary>
public class InterfazPartida : MonoBehaviour
{
    [Header("Elementos del HUD")]
    [Tooltip("Componente TextMeshProUGUI encargado de mostrar en pantalla el contador de piezas recogidas")]
    public TextMeshProUGUI textoPiezas;

    /// <summary>
    /// Consulta en cada fotograma el estado del Singleton GestorPartida y refresca el texto del HUD.
    /// </summary>
    private void Update()
    {
        // Evita errores de referencia nula si el gestor central aún no se ha inicializado
        if (GestorPartida.Instance == null)
            return;

        // Formatea y actualiza el marcador con el formato "PIEZAS: actuales/necesarias"
        textoPiezas.text = "PIEZAS: " +
            GestorPartida.Instance.PiezasRecogidas + "/" + GestorPartida.Instance.piezasNecesarias;
    }
}