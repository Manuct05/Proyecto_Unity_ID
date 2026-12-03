using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla la lógica y navegación de la escena del menú principal.
/// Restaura el estado del cursor y la escala de tiempo al entrar al menú,
/// y gestiona los eventos de los botones para iniciar la partida o cerrar la aplicación.
/// </summary>
public class MenuPrincipal : MonoBehaviour
{
    [Header("Configuración de Escena")]
    [Tooltip("Escribe el nombre exacto de la escena donde está el nivel")]
    public string nombreEscenaJuego = "DEMO";

    /// <summary>
    /// Restablece el flujo normal del tiempo y libera la visibilidad del puntero del ratón
    /// al cargar el menú principal (especialmente útil tras regresar desde una partida pausada).
    /// </summary>
    void Start()
    {
        // Asegura que el cursor sea visible y el tiempo corra normal al volver desde una partida
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// Carga la escena principal del juego configurada en el Inspector.
    /// </summary>
    public void Jugar()
    {
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    /// <summary>
    /// Cierra la aplicación compilada (dentro del editor de Unity muestra un mensaje de confirmación en consola).
    /// </summary>
    public void Salir()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego..."); // Mensaje de prueba dentro del editor
    }
}