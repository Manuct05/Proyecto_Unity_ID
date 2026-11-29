using UnityEngine;

public class PiezaColeccionable  : MonoBehaviour
{
    private bool recogida = false;
    
    void OnTriggerEnter(Collider other){
        if (recogida || !other.CompareTag("Player"))
            return;

        //Comprueba que exista el gestor de partida
        if (GestorPartida.Instance == null)
        {
            Debug.LogWarning("No se ha encontrado el GestorPartida.");
            return;
        }
        recogida = true;
        GestorPartida.Instance.RecogerPieza();

        Debug.Log("¡Pieza recogida!");
        Destroy(gameObject);
    }
}
