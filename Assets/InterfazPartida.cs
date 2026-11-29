using UnityEngine;
using TMPro;
public class InterfazPartida : MonoBehaviour
{
    public TextMeshProUGUI textoPiezas;

    private void Update(){
        if (GestorPartida.Instance == null)
            return;
        textoPiezas.text = "PIEZAS: " +
            GestorPartida.Instance.PiezasRecogidas + "/" + GestorPartida.Instance.piezasNecesarias;
    }
}
