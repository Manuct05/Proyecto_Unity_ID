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

    [Header("Captura del jugador")]
    public float distanciaCaptura =1.5f;
    private NavMeshAgent agente;
    private float tiempoAturdido = 0f;
    private bool jugadorCapturado=false;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();

        // Busca automáticamente la Main Camera si no la asignas a mano
        if (jugador == null && Camera.main != null)
        {
            jugador = Camera.main.transform;
        }
    }

    void Update(){
        if(jugadorCapturado || jugador == null)  return;
        
        Vector3 posicionEntidad = transform.position;
        Vector3 posicionJugador = jugador.position;
        posicionEntidad.y = 0f;
        posicionJugador.y = 0f;
        float distancia = Vector3.Distance(posicionEntidad, posicionJugador);
        
        if(distancia <= distanciaCaptura){
            CapturarJugador();
            return;
        }
        // Si recibió un flash, permanece quieto hasta que pase el tiempo
        if (tiempoAturdido > 0f){
            tiempoAturdido -= Time.deltaTime;
            agente.isStopped = true;
            return;
        }

        agente.isStopped = false;

        if(distancia <= rangoPersecucion){
            //Persigue al jugador
            agente.speed = velocidadPersecucion;
            agente.SetDestination(jugador.position);
        } 
        else {
            //Patrulla hacia puntos aleatorios del suelo azul
            agente.speed = velocidadPatrulla;
            if (!agente.pathPending && agente.remainingDistance <= 0.6f)
            {
                Vector3 puntoAleatorio = ObtenerPuntoAleatorio(transform.position, radioPatrulla);
                agente.SetDestination(puntoAleatorio);
            }
        }
    }

    private void CapturarJugador(){
        jugadorCapturado = true;

        agente.isStopped = true;
        agente.ResetPath();

        if (GestorPartida.Instance != null){
            GestorPartida.Instance.ReiniciarPartida();
        }

        //Muestra la pantalla de derrota
        GestorUI gestorUI = FindFirstObjectByType<GestorUI>();
        if (gestorUI != null){
            gestorUI.MostrarDerrota();
        }
        else{
            Debug.LogError("No se ha encontrado el GestorUI en la escena.");
        }
        Debug.Log("¡La entidad ha atrapado al jugador!");
    }

    // Este método lo llamará CamaraInstantanea al sacar la foto
    public void RecibirFlash(float duracionAturdimiento){
        if(jugadorCapturado) return;
        tiempoAturdido = duracionAturdimiento;
        agente.isStopped = true;
        agente.ResetPath();
    }

    private Vector3 ObtenerPuntoAleatorio(Vector3 origen, float radio){
        Vector3 direccionAleatoria = Random.insideUnitSphere * radio + origen;
        if (NavMesh.SamplePosition(direccionAleatoria, out NavMeshHit hit, radio, NavMesh.AllAreas)){
            return hit.position;
        }
        return origen;
    }
}