using UnityEngine;

public class GestorPartida : MonoBehaviour
{
    public static GestorPartida Instance { get; private set; }

    [Header("Objetivo de la partida")]
    public int piezasNecesarias=10;
    public int piezasRecogidas=0;
    public int PiezasRecogidas => piezasRecogidas;
    public bool SalidaDesbloqueada => piezasRecogidas >= piezasNecesarias;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake(){
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Update is called once per frame
    public void RecogerPieza(){
        if(SalidaDesbloqueada) return;
        piezasRecogidas++;

        Debug.Log("Piezas recogidas: " + piezasRecogidas + "/" + piezasNecesarias);

        if(SalidaDesbloqueada)
        {
            Debug.Log("¡Has conseguido todas las piezas! La salida está desbloqueada.");
        }
    }

    public void ReiniciarPartida(){
        piezasRecogidas = 0;
        Debug.Log("¡Una entidad te ha atrapado! Has perdido todas las piezas.");
    }
}
