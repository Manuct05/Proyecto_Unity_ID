using UnityEngine;

public class PanelInstrucciones : MonoBehaviour
{
    public GameObject cruceta;

    void Start() {
        // Pausa la partida al mostrar las instrucciones
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (cruceta != null) cruceta.SetActive(false);
    }

    public void CerrarPanel(){
        gameObject.SetActive(false);

        // Reanudar la partida
        Time.timeScale = 1f;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cruceta != null) cruceta.SetActive(true);
    }
}