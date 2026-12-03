using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gestiona la interfaz de usuario de fin de partida y la navegación entre escenas.
/// Controla la activación de los paneles de victoria y derrota, la pausa del tiempo de juego,
/// la liberación del cursor y los botones para reintentar o volver al menú principal.
/// </summary>
public class GestorUI : MonoBehaviour
{
    [Header("Paneles de Fin de Partida")]
    [Tooltip("Panel de la interfaz que se muestra cuando el jugador logra escapar con todas las piezas")]
    public GameObject panelVictoria;

    [Tooltip("Panel de la interfaz que se muestra cuando una entidad atrapa al jugador")]
    public GameObject panelDerrota;

    [Header("Escenas")]
    [Tooltip("Nombre exacto de la escena del menú principal tal como aparece en Build Profiles")]
    public string nombreMenuPrincipal = "MenuPrincipal";

    /// <summary>
    /// Restablece la escala de tiempo normal y oculta los paneles de fin de partida al iniciar la escena.
    /// </summary>
    void Start()
    {
        Time.timeScale = 1f;

        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
    }

    /// <summary>
    /// Activa el panel de victoria en pantalla y detiene la simulación para interactuar con los botones.
    /// </summary>
    public void MostrarVictoria()
    {
        panelVictoria.SetActive(true);
        PausarYLiberarRaton();
    }

    /// <summary>
    /// Activa el panel de derrota en pantalla y detiene la simulación para interactuar con los botones.
    /// </summary>
    public void MostrarDerrota()
    {
        panelDerrota.SetActive(true);
        PausarYLiberarRaton();
    }

    /// <summary>
    /// Congela el tiempo de juego y desbloquea el puntero del ratón para permitir hacer clic en la interfaz.
    /// </summary>
    private void PausarYLiberarRaton()
    {
        Time.timeScale = 0f; // Congela el movimiento y la lógica tanto del monstruo como del jugador
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// Restaura el flujo normal del tiempo y recarga la escena actual desde el principio.
    /// </summary>
    public void Reintentar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Restaura el flujo normal del tiempo y carga la escena correspondiente al menú principal.
    /// </summary>
    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreMenuPrincipal);
    }
}