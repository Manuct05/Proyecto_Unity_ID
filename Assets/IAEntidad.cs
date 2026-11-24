using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class IAEntidad : MonoBehaviour
{
    [Header("Objetivo y Distancias")]
    public Transform jugador;
    public float rangoPersecucion = 15f;
    public float radioPatrulla = 12f;

    [Header("Velocidades")]
    public float velocidadPatrulla = 2f;
    public float velocidadPersecucion = 3f;

    private NavMeshAgent agente;
    private float tiempoAturdido = 0f;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();

        // Busca automáticamente la Main Camera si no la asignas a mano
        if (jugador == null && Camera.main != null)
        {
            jugador = Camera.main.transform;
        }
    }

    void Update()
    {
        // Si recibió un flash, permanece quieto hasta que pase el tiempo
        if (tiempoAturdido > 0f)
        {
            tiempoAturdido -= Time.deltaTime;
            agente.isStopped = true;
            return;
        }

        agente.isStopped = false;

        if (jugador != null && Vector3.Distance(transform.position, jugador.position) <= rangoPersecucion)
        {
            // Perseguir al jugador
            agente.speed = velocidadPersecucion;
            agente.SetDestination(jugador.position);
        }
        else
        {
            // Patrullar hacia puntos aleatorios del suelo azul
            agente.speed = velocidadPatrulla;
            if (!agente.pathPending && agente.remainingDistance <= 0.6f)
            {
                Vector3 puntoAleatorio = ObtenerPuntoAleatorio(transform.position, radioPatrulla);
                agente.SetDestination(puntoAleatorio);
            }
        }
    }

    // Este método lo llamará CamaraInstantanea al sacar la foto
    public void RecibirFlash(float duracionAturdimiento)
    {
        tiempoAturdido = duracionAturdimiento;
        agente.isStopped = true;
        agente.ResetPath();
    }

    private Vector3 ObtenerPuntoAleatorio(Vector3 origen, float radio)
    {
        Vector3 direccionAleatoria = Random.insideUnitSphere * radio + origen;
        if (NavMesh.SamplePosition(direccionAleatoria, out NavMeshHit hit, radio, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return origen;
    }
}