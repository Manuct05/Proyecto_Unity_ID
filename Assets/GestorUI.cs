using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorUI : MonoBehaviour
{
    [Header("Paneles de Fin de Partida")]
    public GameObject panelVictoria;
    public GameObject panelDerrota;

    [Header("Escenas")]
    public string nombreMenuPrincipal = "MenuPrincipal";

    void Start()
    {
        Time.timeScale = 1f;
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
    }

    public void MostrarVictoria()
    {
        panelVictoria.SetActive(true);
        PausarYLiberarRaton();
    }

    public void MostrarDerrota()
    {
        panelDerrota.SetActive(true);
        PausarYLiberarRaton();
    }

    private void PausarYLiberarRaton()
    {
        Time.timeScale = 0f; // Congela al monstruo y al jugador
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreMenuPrincipal);
    }
}