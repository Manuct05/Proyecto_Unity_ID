
using UnityEngine;
using TMPro;

public class PuertaSalida : MonoBehaviour
{
    [Header("Referencias")]
    public Transform puerta;
    public GestorUI gestorUI;
    public TextMeshProUGUI textoInteraccion;

    [Header("Apertura")]
    public float anguloApertura = 90f;
    public float velocidadApertura = 2f;

    private bool jugadorCerca = false;
    private bool abierta = false;
    private bool victoriaActivada = false;

    private Transform jugador;
    private Quaternion rotacionCerrada;
    private Quaternion rotacionAbierta;
    private float ladoInicial;

    private void Start(){
        if (puerta == null){
            Debug.LogError("No se ha asignado la puerta en " + name);
            enabled = false;
            return;
        }

        rotacionCerrada = puerta.localRotation;
        rotacionAbierta = rotacionCerrada * Quaternion.Euler(0, anguloApertura, 0);

        if (textoInteraccion != null)
            textoInteraccion.gameObject.SetActive(false);
    }

    private void Update(){
        if (jugadorCerca && !abierta && Input.GetKeyDown(KeyCode.E)){
            if (GestorPartida.Instance != null && GestorPartida.Instance.SalidaDesbloqueada){
                abierta = true;
                OcultarMensaje();
                Debug.Log("¡Puerta abierta!");
            }
            else{
                if (textoInteraccion != null){
                    textoInteraccion.text = "NECESITAS 10 PIEZAS PARA ESCAPAR";
                }
            }
        }

        if (abierta){
            puerta.localRotation = Quaternion.Slerp(
                puerta.localRotation,
                rotacionAbierta,
                Time.deltaTime * velocidadApertura
            );
            ComprobarEscape();
        }
    }

    private void OnTriggerEnter(Collider other){
        if (!other.CompareTag("Player")) return;

        jugador = other.transform;
        jugadorCerca = true;

        float lado = Vector3.Dot(
            jugador.position - puerta.position,
            transform.forward
        );

        ladoInicial = Mathf.Sign(lado);

        if (ladoInicial == 0)
            ladoInicial = 1;

        MostrarMensaje("PULSA [E] PARA ABRIR");
    }

    private void OnTriggerExit(Collider other){
        if (!other.CompareTag("Player")) return;

        jugadorCerca = false;
        jugador = null;
        OcultarMensaje();
    }

    private void MostrarMensaje(string mensaje){
        if (textoInteraccion == null) return;
        textoInteraccion.text = mensaje;
        textoInteraccion.gameObject.SetActive(true);
    }

    private void OcultarMensaje(){
        if (textoInteraccion != null)
            textoInteraccion.gameObject.SetActive(false);
    }

    private void ComprobarEscape(){
        if (victoriaActivada || jugador == null) return;

        float ladoActual = Vector3.Dot(
            jugador.position - puerta.position,
            transform.forward
        );

        if (ladoActual * ladoInicial < -0.2f) {
            victoriaActivada = true;

            if (gestorUI != null)
                gestorUI.MostrarVictoria();
            else
                Debug.LogError("No se ha asignado GestorUI.");
        }
    }
}
