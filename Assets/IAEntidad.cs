using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class IAEntidad : MonoBehaviour
{
    [Header("Objetivo y Distancias")]
    public Transform jugador;
    public float rangoPersecucion = 12f;
    public float radioPatrulla = 16f;

    [Header("Puntos de Patrulla (Para subir y bajar plantas)")]
    public Transform[] puntosPatrulla;

    [Header("Velocidades y Parada")]
    public float velocidadPatrulla = 2f;
    public float velocidadPersecucion = 2.6f;
    public float distanciaAtaque = 1.4f;

    private NavMeshAgent agente;
    private float tiempoAturdido = 0f;
    private float tiempoPatrullaActual = 0f;
    private int indicePuntoActual = -1;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();

        if (jugador == null && Camera.main != null)
        {
            jugador = Camera.main.transform;
        }

        ElegirNuevoDestinoPatrulla();
    }

    void Update()
    {
        if (tiempoAturdido > 0f)
        {
            tiempoAturdido -= Time.deltaTime;
            agente.isStopped = true;
            return;
        }

        agente.isStopped = false;

        if (jugador != null && Vector3.Distance(transform.position, jugador.position) <= rangoPersecucion)
        {
            agente.speed = velocidadPersecucion;
            agente.stoppingDistance = distanciaAtaque;
            agente.SetDestination(jugador.position);
        }
        else
        {
            agente.speed = velocidadPatrulla;
            agente.stoppingDistance = 0.3f;
            tiempoPatrullaActual += Time.deltaTime;

            bool haLlegado = !agente.pathPending && agente.remainingDistance <= agente.stoppingDistance + 0.25f;
            bool tiempoAgotado = tiempoPatrullaActual >= 15f;

            if (haLlegado || tiempoAgotado)
            {
                ElegirNuevoDestinoPatrulla();
            }
        }
    }

    private void ElegirNuevoDestinoPatrulla()
    {
        tiempoPatrullaActual = 0f;

        if (puntosPatrulla != null && puntosPatrulla.Length > 0)
        {
            int nuevoIndice = Random.Range(0, puntosPatrulla.Length);
            if (puntosPatrulla.Length > 1 && nuevoIndice == indicePuntoActual)
            {
                nuevoIndice = (nuevoIndice + 1) % puntosPatrulla.Length;
            }

            indicePuntoActual = nuevoIndice;
            if (puntosPatrulla[indicePuntoActual] != null)
            {
                agente.SetDestination(puntosPatrulla[indicePuntoActual].position);
                return;
            }
        }

        Vector3 puntoAleatorio = ObtenerPuntoAleatorio(transform.position, radioPatrulla);
        agente.SetDestination(puntoAleatorio);
    }

    public void RecibirFlash(float duracionAturdimiento)
    {
        tiempoAturdido = duracionAturdimiento;
        agente.isStopped = true;
        agente.ResetPath();
    }

    private Vector3 ObtenerPuntoAleatorio(Vector3 origen, float radio)
    {
        for (int i = 0; i < 8; i++)
        {
            Vector3 direccionAleatoria = Random.insideUnitSphere * radio + origen;
            if (NavMesh.SamplePosition(direccionAleatoria, out NavMeshHit hit, 3.5f, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }
        return origen;
    }
}