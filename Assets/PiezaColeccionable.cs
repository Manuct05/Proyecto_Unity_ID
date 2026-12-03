using UnityEngine;

/// <summary>
/// Representa cada pieza coleccionable repartida por el escenario.
/// Detecta el contacto con el jugador mediante un volumen Trigger, notifica la recolección
/// al gestor central de la partida y elimina el objeto de la escena.
/// </summary>
public class PiezaColeccionable : MonoBehaviour
{
    /// <summary>
    /// Bandera de seguridad que evita que una misma pieza se contabilice más de una vez
    /// si varios colliders del jugador entran en el trigger durante el mismo fotograma.
    /// </summary>
    private bool recogida = false;

    /// <summary>
    /// Detecta cuando un collider entra en el área de recogida de la pieza, valida que sea
    /// el jugador y registra el progreso en GestorPartida antes de destruir el objeto.
    /// </summary>
    /// <param name="other">Collider del objeto que ha entrado en el volumen trigger.</param>
    void OnTriggerEnter(Collider other)
    {
        // Ignora el contacto si la pieza ya fue procesada o si el objeto no pertenece al jugador
        if (recogida || !other.CompareTag("Player"))
            return;

        // Comprueba que exista una instancia activa del gestor central de la partida
        if (GestorPartida.Instance == null)
        {
            Debug.LogWarning("No se ha encontrado el GestorPartida.");
            return;
        }

        // Marca la pieza como recogida, actualiza el contador global y la elimina de la escena
        recogida = true;
        GestorPartida.Instance.RecogerPieza();

        Debug.Log("¡Pieza recogida!");
        Destroy(gameObject);
    }
}