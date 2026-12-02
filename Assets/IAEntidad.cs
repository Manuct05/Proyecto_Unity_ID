using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class IAEntidad : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;

    [Header("Movimiento y Detección")]
    public float velocidadPatrulla = 2.2f;
    public float velocidadPersecucion = 4.5f;
    public float rangoPersecucion = 10f;
    public float distanciaAtaque = 1.4f;
    public float radioPatrulla = 15f;
    public float alturaMaximaPiso = 2.8f;
    public bool soloPatrulla = false;

    [Header("Aturdimiento y Revelado por Flash")]
    public float duracionAturdimiento = 4f;
    public string nombreCapaVisible = "Default";
    public Light luzRevelacion;
    public Color colorIluminacion = new Color(0.8f, 0.9f, 1f);
    public float intensidadLuz = 5f;
    public bool iluminarSiluetaMaterial = true;

    [Header("Audio 3D (Opcional)")]
    public AudioSource sonidoEntidad;

    private NavMeshAgent agente;
    private NavMeshPath camino;
    private Animator animador;
    private Collider[] collidersEntidad;
    private Collider[] collidersJugador;
    private Material[] materialesInstanciados;
    private Color[] coloresEmisionOriginales;

    private int capaOriginal;
    private int capaVisible;
    private float tiempoAturdido = 0f;
    private bool estaAturdido = false;
    private float tiempoPatrullaActual = 0f;
    private bool juegoTerminado = false;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        camino = new NavMeshPath();
        animador = GetComponentInChildren<Animator>();
        collidersEntidad = GetComponentsInChildren<Collider>();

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

    private void ConfigurarIluminacionRevelado()
    {
        // Si no asignaste una luz hija en el Inspector, crea una Point Light automáticamente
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

        // Restaurar invisibilidad, movimiento y colisiones al terminar el aturdimiento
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

    public void ElegirNuevoDestinoPatrulla()
    {
        if (agente == null || !agente.isOnNavMesh)
            return;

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

        tiempoPatrullaActual = 9f;
    }

    // Llamado desde CamaraInstantanea.cs al fotografiar a la entidad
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

        // Hace visible la figura del monstruo en la cámara principal y la ilumina
        CambiarCapaRecursiva(transform, capaVisible);
        ActualizarIntensidadRevelado(1f);
        IgnorarColisionConJugador(true);
    }

    private void CambiarCapaRecursiva(Transform objetivo, int nuevaCapa)
    {
        objetivo.gameObject.layer = nuevaCapa;
        foreach (Transform hijo in objetivo)
        {
            // Evita cambiar la capa de la luz automática si no es necesario
            CambiarCapaRecursiva(hijo, nuevaCapa);
        }
    }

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

    private void OnTriggerEnter(Collider other)
    {
        ComprobarContactoJugador(other);
    }

    private void OnTriggerStay(Collider other)
    {
        ComprobarContactoJugador(other);
    }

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

    public void RecibirFlash()
    {
        Aturdir(duracionAturdimiento);
    }

    public void RecibirFlash(float duracion)
    {
        Aturdir(duracion);
    }
}