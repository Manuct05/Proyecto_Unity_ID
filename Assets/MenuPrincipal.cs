using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [Tooltip("Escribe el nombre exacto de la escena donde está el nivel")]
    public string nombreEscenaJuego = "DEMO";

    void Start()
    {
        // Asegura que el cursor sea visible y el tiempo corra normal al volver desde una partida
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Jugar()
    {
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego..."); // Mensaje de prueba dentro del editor
    }
}