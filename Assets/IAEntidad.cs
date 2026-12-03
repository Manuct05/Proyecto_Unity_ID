using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Controla la inteligencia artificial, navegación y reacciones de cada entidad enemiga.
/// Gestiona la patrulla aleatoria por planta mediante NavMesh, la detección y persecución del jugador
/// filtrada por altura, y el estado de aturdimiento, revelado visual e inmunidad al contacto
/// cuando recibe el flash de la cámara instantánea.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class IAEntidad : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Transform del jugador a rastrear (si se deja vacío, se busca automáticamente por etiqueta Player o MainCamera)")]
    public Transform jugador;

    [Header("Movimiento y Detección")]
    [Tooltip("Velocidad de desplazamiento durante la patrulla aleatoria (m/s)")]
    public float velocidadPatrulla = 2.2f;

    [Tooltip("Velocidad de desplazamiento al perseguir al jugador (m/s)")]
    public float velocidadPersecucion = 4.5f;

    [Tooltip("Distancia máxima en metros a la que la entidad detecta e inicia la persecución")]
    public float rangoPersecucion = 10f;

    [Tooltip("Distancia mínima de alcance a la que la entidad atrapa al jugador")]
    public float distanciaAtaque = 1.4f;

    [Tooltip("Radio máximo en metros para calcular destinos aleatorios de patrulla en su misma planta")]
    public float radioPatrulla = 15f;

    [Tooltip("Diferencia máxima de altura (eje Y) permitida para detectar al jugador y evitar persecuciones entre pisos")]
    public float alturaMaximaPiso = 2.8f;

    [Tooltip("Si está activado, la entidad solo patrulla su planta sin perseguir al jugador")]
    public bool soloPatrulla = false;

    [Header("Aturdimiento y Revelado por Flash")]
    [Tooltip("Duración por defecto en segundos que la entidad permanece paralizada y visible tras ser fotografiada")]
    public float duracionAturdimiento = 4f;

    [Tooltip("Nombre de la capa visible para la cámara principal a la que cambia temporalmente durante el revelado")]
    public string nombreCapaVisible = "Default";

    [Tooltip("Luz puntual que ilumina la figura de la entidad al revelarse (se crea automáticamente si se deja vacía)")]
    public Light luzRevelacion;

    [Tooltip("Color de la iluminación y del brillo de silueta al revelar la entidad")]
    public Color colorIluminacion = new Color(0.8f, 0.9f, 1f);

    [Tooltip("Intensidad máxima de la luz puntual durante el revelado")]
    public float intensidadLuz = 5f;

    [Tooltip("Si está activado, añade brillo emisivo temporal a los materiales del modelo para resaltar su silueta")]
    public bool iluminarSiluetaMaterial = true;

    [Header("Audio 3D (Opcional)")]
    [Tooltip("Fuente de audio espacial 3D que permite al jugador ubicar de oído a la entidad")]
    public AudioSource sonidoEntidad;

    /// <summary>Componente de navegación encargado de desplazar a la entidad sobre la malla NavMesh.</summary>
    private NavMeshAgent agente;

    /// <summary>Ruta calculada usada para verificar si existe un camino libre sin obstáculos hasta el objetivo.</summary>
    private NavMeshPath camino;

    /// <summary>Controlador de animaciones del modelo 3D hijo para congelar su pose al recibir el flash.</summary>
    private Animator animador;

    /// <summary>Lista de todos los colliders de la entidad para desactivar su choque físico al aturdirla.</summary>
    private Collider[] collidersEntidad;

    /// <summary>Lista de colliders pertenecientes a la jerarquía del jugador.</summary>
    private Collider[] collidersJugador;

    /// <summary>Instancias propias de los materiales del modelo para modificar su emisión sin afectar al Prefab.</summary>
    private Material[] materialesInstanciados;

    /// <summary>Colores de emisión originales almacenados para restaurar el aspecto base tras el revelado.</summary>
    private Color[] coloresEmisionOriginales;

    /// <summary>Índice de la capa original ("Entidad") oculta para la cámara principal.</summary>
    private int capaOriginal;

    /// <summary>Índice de la capa visible asignada temporalmente durante el aturdimiento.</summary>
    private int capaVisible;

    /// <summary>Tiempo restante en segundos del efecto de parálisis y revelado por flash.</summary>
    private float tiempoAturdido = 0f;

    /// <summary>Indica si la entidad se encuentra actualmente bajo los efectos del flash.</summary>
    private bool estaAturdido = false;

    /// <summary>Temporizador acumulado en el tramo de patrulla actual para evitar bloqueos prolongados.</summary>
    private float tiempoPatrullaActual = 0f;

    /// <summary>Bandera de control para detener la lógica una vez activada la derrota.</summary>
    private bool juegoTerminado = false;

    /// <summary>
    /// Inicializa componentes, capas de visibilidad, referencias al jugador, sistema de iluminación
    /// de revelado y lanza el primer destino de patrulla aleatoria.
    /// </summary>
    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        camino = new NavMeshPath();
        animador = GetComponentInChildren<Animator>();
        collidersEntidad = GetComponentsInChildren<Collider>();

        // Almacena la capa invisible de partida y resuelve el índice de la capa visible
        capaOriginal = gameObject.layer;
        int idCapa = LayerMask.NameToLayer(nombreCapaVisible);
        capaVisible = (idCapa != -1) ? idCapa : 0;

        if (sonidoEntidad == null)
        {
            sonidoEntidad = GetComponent<AudioSource>();
        }

        // Busca al jugador automáticamente si no está asignado en el Inspector
        if (jugador == null)
        {
            GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
            if (objJugador != null)
            {
                jugador = objJugador.transform;
            }
            else if (Camera.main != null)
            {
                jugador = Camera.main.transform;
            }
        }

        if (jugador != null)
        {
            collidersJugador = jugador.root.GetComponentsInChildren<Collider>();
        }

        ConfigurarIluminacionRevelado();
        ElegirNuevoDestinoPatrulla();
    }

    /// <summary>
    /// Prepara la luz puntual de revelado (creándola si no existe) y guarda copias de los materiales
    /// y sus valores de emisión originales para iluminar la silueta de forma independiente.
    /// </summary>
    private void ConfigurarIluminacionRevelado()
    {
        // Si no se asignó una luz hija en el Inspector, crea una Point Light automáticamente
        if (luzRevelacion == null)
        {
            GameObject objLuz = new GameObject("LuzRevelacion_Auto");
            objLuz.transform.SetParent(transform);
            objLuz.transform.localPosition = new Vector3(0f, 1.2f, 0f);

            luzRevelacion = objLuz.AddComponent<Light>();
            luzRevelacion.type = LightType.Point;
            luzRevelacion.range = 4.5f;
            luzRevelacion.shadows = LightShadows.None;
        }

        luzRevelacion.color = colorIluminacion;
        luzRevelacion.intensity = 0f;
        luzRevelacion.enabled = false;

        // Guarda instancias propias de los materiales para iluminar solo a esta entidad
        if (iluminarSiluetaMaterial)
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            var listaMats = new System.Collections.Generic.List<Material>();
            var listaColores = new System.Collections.Generic.List<Color>();

            foreach (Renderer rend in renderers)
            {
                foreach (Material mat in rend.materials)
                {
                    listaMats.Add(mat);
                    if (mat.HasProperty("_EmissionColor"))
                    {
                        listaColores.Add(mat.GetColor("_EmissionColor"));
                    }
                    else
                    {
                        listaColores.Add(Color.black);
                    }
                }
            }

            materialesInstanciados = listaMats.ToArray();
            coloresEmisionOriginales = listaColores.ToArray();
        }
    }

    /// <summary>
    /// Ejecuta en cada fotograma la máquina de estados de la entidad:
    /// 1) Estado congelado/revelado, 2) Detección del jugador en su misma planta, y 3) Persecución o patrulla.
    /// </summary>
    void Update()
    {
        if (juegoTerminado || agente == null || !agente.isOnNavMesh)
            return;

        // 1. Estado congelado y revelado por el flash de la cámara
        if (tiempoAturdido > 0f)
        {
            tiempoAturdido -= Time.deltaTime;
            agente.isStopped = true;
            agente.velocity = Vector3.zero;

            // Desvanece progresivamente la luz en el último 1.5 segundo antes de volver a ser invisible
            float factorDesvanecimiento = Mathf.Clamp01(tiempoAturdido / 1.5f);
            ActualizarIntensidadRevelado(factorDesvanecimiento);
            return;
        }

        // Restaurar invisibilidad, movimiento, animación y colisiones al terminar el aturdimiento
        if (estaAturdido)
        {
            estaAturdido = false;
            agente.isStopped = false;
            agente.updateRotation = true;

            if (animador != null)
            {
                animador.speed = 1f;
            }

            CambiarCapaRecursiva(transform, capaOriginal);
            ApagarRevelado();
            IgnorarColisionConJugador(false);
        }

        // 2. Comprobación de persecución (solo si no tiene activado soloPatrulla)
        bool puedePerseguir = false;
        float distanciaJugador = Mathf.Infinity;

        if (!soloPatrulla && jugador != null)
        {
            float diferenciaAltura = Mathf.Abs(transform.position.y - jugador.position.y);
            distanciaJugador = Vector3.Distance(transform.position, jugador.position);

            // Solo persigue si están en la misma planta, dentro del rango y sin bloqueos en el NavMesh
            if (diferenciaAltura <= alturaMaximaPiso && distanciaJugador <= rangoPersecucion)
            {
                agente.CalculatePath(jugador.position, camino);
                if (camino.status == NavMeshPathStatus.PathComplete)
                {
                    puedePerseguir = true;
                }
            }
        }

        // 3. Ejecutar persecución o patrulla aleatoria
        if (puedePerseguir)
        {
            agente.speed = velocidadPersecucion;
            agente.stoppingDistance = distanciaAtaque;
            agente.SetDestination(jugador.position);

            if (distanciaJugador <= distanciaAtaque)
            {
                ActivarDerrota();
            }
        }
        else
        {
            agente.speed = velocidadPatrulla;
            agente.stoppingDistance = 0.3f;
            tiempoPatrullaActual += Time.deltaTime;

            bool haLlegado = !agente.pathPending && agente.remainingDistance <= agente.stoppingDistance + 0.35f;
            bool tiempoAgotado = tiempoPatrullaActual >= 10f;

            if (haLlegado || tiempoAgotado)
            {
                ElegirNuevoDestinoPatrulla();
            }
        }
    }

    /// <summary>
    /// Busca un punto aleatorio navegable dentro del radio de patrulla situado en la misma planta
    /// y con un camino accesible sin cruzar obstáculos de escalera.
    /// </summary>
    public void ElegirNuevoDestinoPatrulla()
    {
        if (agente == null || !agente.isOnNavMesh)
            return;

        // Realiza hasta 15 intentos para muestrear una posición válida sobre el NavMesh
        for (int i = 0; i < 15; i++)
        {
            Vector2 desplazamiento2D = Random.insideUnitCircle * radioPatrulla;
            Vector3 puntoCandidato = transform.position + new Vector3(desplazamiento2D.x, 0f, desplazamiento2D.y);

            if (NavMesh.SamplePosition(puntoCandidato, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            {
                float diferenciaAltura = Mathf.Abs(hit.position.y - transform.position.y);
                if (diferenciaAltura <= alturaMaximaPiso)
                {
                    agente.CalculatePath(hit.position, camino);
                    if (camino.status == NavMeshPathStatus.PathComplete)
                    {
                        agente.SetDestination(hit.position);
                        tiempoPatrullaActual = 0f;
                        return;
                    }
                }
            }
        }

        // Si ningún intento cayó en suelo válido, reintenta tras 1 segundo
        tiempoPatrullaActual = 9f;
    }

    /// <summary>
    /// Paraliza completamente a la entidad, la hace visible iluminando su silueta
    /// y desactiva sus colisiones con el jugador durante el tiempo indicado.
    /// </summary>
    /// <param name="duracion">Tiempo en segundos que durará el estado de aturdimiento.</param>
    public void Aturdir(float duracion)
    {
        tiempoAturdido = duracion;
        estaAturdido = true;

        if (agente != null && agente.isOnNavMesh)
        {
            agente.isStopped = true;
            agente.velocity = Vector3.zero;
            agente.updateRotation = false;
            agente.ResetPath();
        }

        if (animador != null)
        {
            animador.speed = 0f;
        }

        // Hace visible la figura del monstruo en la cámara principal, la ilumina y permite atravesarla
        CambiarCapaRecursiva(transform, capaVisible);
        ActualizarIntensidadRevelado(1f);
        IgnorarColisionConJugador(true);
    }

    /// <summary>
    /// Cambia la capa (Layer) de un objeto y de todos sus hijos de forma recursiva.
    /// </summary>
    /// <param name="objetivo">Transform raíz cuya jerarquía cambiará de capa.</param>
    /// <param name="nuevaCapa">Índice numérico de la capa de destino.</param>
    private void CambiarCapaRecursiva(Transform objetivo, int nuevaCapa)
    {
        objetivo.gameObject.layer = nuevaCapa;
        foreach (Transform hijo in objetivo)
        {
            CambiarCapaRecursiva(hijo, nuevaCapa);
        }
    }

    /// <summary>
    /// Modula la intensidad de la luz puntual y el brillo emisivo de los materiales según el factor de desvanecimiento.
    /// </summary>
    /// <param name="factor">Valor normalizado entre 0 (apagado) y 1 (máxima intensidad).</param>
    private void ActualizarIntensidadRevelado(float factor)
    {
        if (luzRevelacion != null)
        {
            luzRevelacion.enabled = factor > 0.01f;
            luzRevelacion.color = colorIluminacion;
            luzRevelacion.intensity = intensidadLuz * factor;
        }

        if (iluminarSiluetaMaterial && materialesInstanciados != null)
        {
            for (int i = 0; i < materialesInstanciados.Length; i++)
            {
                Material mat = materialesInstanciados[i];
                if (mat != null && mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION");
                    Color brillo = colorIluminacion * (0.45f * factor);
                    mat.SetColor("_EmissionColor", coloresEmisionOriginales[i] + brillo);
                }
            }
        }
    }

    /// <summary>
    /// Apaga por completo la luz de revelado y restaura los colores de emisión originales de los materiales.
    /// </summary>
    private void ApagarRevelado()
    {
        if (luzRevelacion != null)
        {
            luzRevelacion.intensity = 0f;
            luzRevelacion.enabled = false;
        }

        if (iluminarSiluetaMaterial && materialesInstanciados != null)
        {
            for (int i = 0; i < materialesInstanciados.Length; i++)
            {
                Material mat = materialesInstanciados[i];
                if (mat != null && mat.HasProperty("_EmissionColor"))
                {
                    mat.SetColor("_EmissionColor", coloresEmisionOriginales[i]);
                }
            }
        }
    }

    /// <summary>
    /// Activa o desactiva la detección física de colisiones entre la entidad y el jugador
    /// para permitir escapar en pasillos estrechos mientras el enemigo está aturdido.
    /// </summary>
    /// <param name="ignorar">True para atravesar a la entidad sin chocar; false para restaurar el bloqueo físico.</param>
    private void IgnorarColisionConJugador(bool ignorar)
    {
        if (collidersEntidad == null || collidersJugador == null)
            return;

        foreach (Collider colEntidad in collidersEntidad)
        {
            if (colEntidad == null || !colEntidad.enabled)
                continue;

            foreach (Collider colJugador in collidersJugador)
            {
                if (colJugador == null || !colJugador.enabled)
                    continue;

                Physics.IgnoreCollision(colEntidad, colJugador, ignorar);
            }
        }
    }

    /// <summary>
    /// Detecta el inicio de contacto del trigger de la entidad con otro collider.
    /// </summary>
    /// <param name="other">Collider que entra en el área de detección.</param>
    private void OnTriggerEnter(Collider other)
    {
        ComprobarContactoJugador(other);
    }

    /// <summary>
    /// Detecta el contacto continuo mientras un collider permanece dentro del trigger de la entidad.
    /// </summary>
    /// <param name="other">Collider que permanece dentro del área de detección.</param>
    private void OnTriggerStay(Collider other)
    {
        ComprobarContactoJugador(other);
    }

    /// <summary>
    /// Verifica si el collider pertenece al jugador en la misma planta y activa la derrota
    /// siempre que la entidad no esté aturdida.
    /// </summary>
    /// <param name="other">Collider a evaluar.</param>
    private void ComprobarContactoJugador(Collider other)
    {
        if (juegoTerminado || tiempoAturdido > 0f || estaAturdido)
            return;

        if (other.CompareTag("Player") || (jugador != null && other.transform.root == jugador.root))
        {
            float diferenciaAltura = Mathf.Abs(transform.position.y - other.transform.position.y);
            if (diferenciaAltura <= alturaMaximaPiso)
            {
                ActivarDerrota();
            }
        }
    }

    /// <summary>
    /// Detiene a la entidad, libera el puntero del ratón y muestra la pantalla de derrota a través de GestorUI.
    /// </summary>
    private void ActivarDerrota()
    {
        if (juegoTerminado)
            return;

        juegoTerminado = true;
        agente.isStopped = true;
        agente.velocity = Vector3.zero;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GestorUI gestorUI = FindAnyObjectByType<GestorUI>();
        if (gestorUI != null)
        {
            gestorUI.MostrarDerrota();
        }
    }

    /// <summary>
    /// Punto de entrada invocado al recibir el flash de la cámara usando la duración configurada en el Inspector.
    /// </summary>
    public void RecibirFlash()
    {
        Aturdir(duracionAturdimiento);
    }

    /// <summary>
    /// Punto de entrada invocado al recibir el flash de la cámara especificando una duración concreta.
    /// </summary>
    /// <param name="duracion">Tiempo en segundos que permanecerá aturdida y revelada la entidad.</param>
    public void RecibirFlash(float duracion)
    {
        Aturdir(duracion);
    }
}