using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Controla el funcionamiento de la cámara instantánea del jugador.
/// Gestiona el disparo del flash, el renderizado manual de la cámara secundaria hacia una RenderTexture,
/// el efecto visual de revelado progresivo en el papel fotográfico y la detección de entidades ocultas.
/// </summary>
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
    [Tooltip("Tiempo en segundos que permanece encendido el destello del flash")]
    public float duracionFlash = 0.1f;

    [Tooltip("Tiempo en segundos que tarda la fotografía en aclararse por completo")]
    public float tiempoRevelado = 2.0f;

    [Tooltip("Tiempo mínimo de espera (cooldown) entre un disparo y el siguiente")]
    public float tiempoEntreFotos = 2.0f;

    /// <summary>Instancia local del material del papel fotográfico para modificar su color sin alterar el asset original.</summary>
    private Material materialFoto;

    /// <summary>Controla si la cámara está lista para disparar o si se encuentra en tiempo de recarga.</summary>
    private bool puedeDisparar = true;

    /// <summary>
    /// Inicializa el estado visual del papel fotográfico en negro y apaga la luz del flash al comenzar la escena.
    /// </summary>
    void Start()
    {
        // Obtenemos una instancia del material del Quad y lo ponemos negro (sin revelar) al empezar
        materialFoto = papelFotografico.material;
        materialFoto.color = Color.black;

        if (luzFlash != null)
            luzFlash.enabled = false;
    }

    /// <summary>
    /// Comprueba en cada fotograma si el jugador pulsa el botón de disparo bajo condiciones válidas.
    /// </summary>
    void Update()
    {
        // Dispara solo si el juego no está pausado (timeScale > 0), el ratón no está sobre un menú UI,
        // se pulsa clic izquierdo (0) y ha finalizado el tiempo de recarga
        if (Time.timeScale > 0f && !EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButtonDown(0) && puedeDisparar)
        {
            StartCoroutine(ProcesoFoto());
        }
    }

    /// <summary>
    /// Corrutina que ejecuta la secuencia completa de captura: audio, encendido de flash,
    /// renderizado de la cámara secundaria, detección de enemigos, revelado gradual y enfriamiento.
    /// </summary>
    /// <returns>Iterador de espera entre fotogramas y temporizadores de la corrutina.</returns>
    private IEnumerator ProcesoFoto()
    {
        // Bloqueamos nuevos disparos hasta que termine el ciclo completo
        puedeDisparar = false;
        float momentoDisparo = Time.time;

        if (sonidoObturador != null)
            sonidoObturador.Play();

        // 1. Encendemos el flash ANTES de renderizar para que la escena salga iluminada en la captura
        if (luzFlash != null)
            luzFlash.enabled = true;

        // 2. Forzamos el renderizado manual de este fotograma en la RenderTexture y comprobamos impactos
        camaraFotos.Render();
        DetectarEntidadesEnFlash();

        // 3. Mantenemos el fogonazo durante la duración configurada y lo apagamos
        yield return new WaitForSeconds(duracionFlash);
        if (luzFlash != null)
            luzFlash.enabled = false;

        // 4. Revelado progresivo: interpola el color del Quad de negro a blanco durante 'tiempoRevelado'
        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < tiempoRevelado)
        {
            tiempoTranscurrido += Time.deltaTime;
            float progreso = tiempoTranscurrido / tiempoRevelado;
            materialFoto.color = Color.Lerp(Color.black, Color.white, progreso);
            yield return null; // Espera al siguiente fotograma para suavizar la transición
        }

        // Aseguramos el color blanco final para mostrar la imagen revelada al 100 %
        materialFoto.color = Color.white;

        // 5. Si el revelado ha durado menos que el tiempo mínimo entre fotos, esperamos el resto del cooldown
        float tiempoRestante = tiempoEntreFotos - (Time.time - momentoDisparo);
        if (tiempoRestante > 0)
        {
            yield return new WaitForSeconds(tiempoRestante);
        }

        puedeDisparar = true;
    }

    /// <summary>
    /// Detecta qué entidades se encuentran dentro del alcance, ángulo de visión y línea de visión directa
    /// de la cámara en el momento del flash para aturdirlas y revelarlas.
    /// </summary>
    private void DetectarEntidadesEnFlash()
    {
        // Obtenemos la máscara de bits correspondiente exclusivamente a la capa "Entidad"
        int mascaraEntidad = LayerMask.GetMask("Entidad");

        // Busca todos los colliders de la capa "Entidad" en un radio esférico de 15 metros
        Collider[] objetivos = Physics.OverlapSphere(transform.position, 15f, mascaraEntidad);

        foreach (Collider col in objetivos)
        {
            Vector3 centroMonstruo = col.bounds.center;
            Vector3 direccion = (centroMonstruo - transform.position).normalized;

            // Comprueba que la entidad esté dentro del cono frontal de la cámara (ángulo menor a 40 grados)
            if (Vector3.Angle(transform.forward, direccion) < 40f)
            {
                // Lanza una línea de comprobación ignorando la capa "Entidad" (~mascaraEntidad)
                // para verificar que no haya paredes u obstáculos bloqueando la luz del flash
                if (!Physics.Linecast(transform.position, centroMonstruo, ~mascaraEntidad))
                {
                    IAEntidad ia = col.GetComponentInParent<IAEntidad>();
                    if (ia != null)
                    {
                        ia.RecibirFlash(4f); // Paraliza y revela al monstruo durante 4 segundos
                    }
                }
            }
        }
    }
}