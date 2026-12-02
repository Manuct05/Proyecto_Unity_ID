using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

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
    public float tiempoEntreFotos = 2.0f;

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
        if (Time.timeScale > 0f && !EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButtonDown(0) && puedeDisparar)
        {
            StartCoroutine(ProcesoFoto());
        }
    }

    private IEnumerator ProcesoFoto()
    {
        // Bloqueamos nuevos disparos hasta que termine de revelarse
        puedeDisparar = false;
        float momentoDisparo = Time.time;
        if (sonidoObturador != null)
            sonidoObturador.Play();

        // 1. Encendemos el flash ANTES de renderizar para que la foto salga iluminada
        if (luzFlash != null)
            luzFlash.enabled = true;

        // 2. Capturamos exactamente este fotograma en la RenderTexture
        camaraFotos.Render();
        DetectarEntidadesEnFlash();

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
        float tiempoRestante= tiempoEntreFotos - (Time.time - momentoDisparo);
        if (tiempoRestante > 0){
            yield return new WaitForSeconds(tiempoRestante);
        }
        puedeDisparar = true;
    }

    private void DetectarEntidadesEnFlash()
    {
        int mascaraEntidad = LayerMask.GetMask("Entidad");
        // Busca entidades dentro de los 15 metros de alcance del flash
        Collider[] objetivos = Physics.OverlapSphere(transform.position, 15f, mascaraEntidad);

        foreach (Collider col in objetivos)
        {
            Vector3 centroMonstruo = col.bounds.center;
            Vector3 direccion = (centroMonstruo - transform.position).normalized;

            // Comprueba que esté dentro del ángulo frontal de la cámara
            if (Vector3.Angle(transform.forward, direccion) < 40f)
            {
                // Comprueba que no haya una pared bloqueando el flash
                if (!Physics.Linecast(transform.position, centroMonstruo, ~mascaraEntidad))
                {
                    IAEntidad ia = col.GetComponentInParent<IAEntidad>();
                    if (ia != null)
                    {
                        ia.RecibirFlash(4f); // Paraliza al monstruo durante 4 segundos
                    }
                }
            }
        }
    }
}