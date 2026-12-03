using UnityEngine;

/// <summary>
/// Controla el panel inicial de instrucciones y controles al comenzar la partida.
/// Pausa el tiempo de juego, libera el cursor y oculta la cruceta central mientras el panel está activo,
/// restaurando la jugabilidad en primera persona cuando el jugador cierra la ventana.
/// </summary>
public class PanelInstrucciones : MonoBehaviour
{
    [Header("Elementos del HUD")]
    [Tooltip("Objeto de la interfaz que representa el puntero o cruceta central de apuntado")]
    public GameObject cruceta;

    /// <summary>
    /// Congela el tiempo de juego, desbloquea el puntero del ratón y oculta la cruceta
    /// al mostrarse el panel de bienvenida al inicio de la escena.
    /// </summary>
    void Start()
    {
        // Pausa la partida al mostrar las instrucciones para evitar que las entidades actúen mientras se lee
        Time.timeScale = 0f;

        // Libera y muestra el cursor para que el jugador pueda pulsar el botón de continuar
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (cruceta != null) cruceta.SetActive(false);
    }

    /// <summary>
    /// Oculta el panel de instrucciones, reanuda el tiempo de juego, bloquea el cursor en el centro
    /// y vuelve a mostrar la cruceta para comenzar a jugar.
    /// </summary>
    public void CerrarPanel()
    {
        gameObject.SetActive(false);

        // Reanuda la simulación física y la lógica de las entidades
        Time.timeScale = 1f;

        // Bloquea y oculta el puntero del ratón para el control de cámara en primera persona
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cruceta != null) cruceta.SetActive(true);
    }
}