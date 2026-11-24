using System.Collections;
using UnityEngine;

public class CamaraInstantanea : MonoBehaviour
{
    [Header("Referencias de la Cámara")]
    [Tooltip("La segunda cámara que tiene asignada la RenderTexture y ve la capa Entidad")]
    public Camera camaraFotos;

    [Tooltip("El MeshRenderer del Quad que hace de papel fotográfico en la mano")]
    public MeshRenderer papelFotografico;

    [Header("Efectos de Disparo")]
    [Tooltip("Luz Spot Light que ilumina la sala al disparar")]
    public Light luzFlash;

    [Tooltip("Sonido opcional del obturador al hacer la foto")]
    public AudioSource sonidoObturador;

    [Header("Ajustes de Tiempo")]
    public float duracionFlash = 0.1f;
    public float tiempoRevelado = 2.0f;

    private Material materialFoto;
    private bool puedeDisparar = true;

    void Start()
    {
        // Obtenemos una instancia del material del Quad y lo ponemos negro al empezar
        materialFoto = papelFotografico.material;
        materialFoto.color = Color.black;

        if (luzFlash != null)
            luzFlash.enabled = false;
    }

    void Update()
    {
        // Clic izquierdo del ratón (0)
        if (Input.GetMouseButtonDown(0) && puedeDisparar)
        {
            StartCoroutine(ProcesoFoto());
        }
    }

    private IEnumerator ProcesoFoto()
    {
        // Bloqueamos nuevos disparos hasta que termine de revelarse
        puedeDisparar = false;

        if (sonidoObturador != null)
            sonidoObturador.Play();

        // 1. Encendemos el flash ANTES de renderizar para que la foto salga iluminada
        if (luzFlash != null)
            luzFlash.enabled = true;

        // 2. Capturamos exactamente este fotograma en la RenderTexture
        camaraFotos.Render();

        // 3. Esperamos una décima de segundo y apagamos el flash
        yield return new WaitForSeconds(duracionFlash);
        if (luzFlash != null)
            luzFlash.enabled = false;

        // 4. Revelado progresivo de negro a blanco durante 2 segundos
        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < tiempoRevelado)
        {
            tiempoTranscurrido += Time.deltaTime;
            float progreso = tiempoTranscurrido / tiempoRevelado;
            materialFoto.color = Color.Lerp(Color.black, Color.white, progreso);
            yield return null; // Espera al siguiente fotograma
        }

        materialFoto.color = Color.white;
        puedeDisparar = true;
    }
}