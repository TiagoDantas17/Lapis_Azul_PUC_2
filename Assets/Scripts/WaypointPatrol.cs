using UnityEngine;
using UnityEngine.AI;

// O guarda anda de waypoint em waypoint, em ciclo
[RequireComponent(typeof(NavMeshAgent))]
public class WaypointPatrol : MonoBehaviour
{
    public Transform[] waypoints;
    public float waitTime = 1.5f;

    NavMeshAgent agent;
    int current;
    float timer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (waypoints.Length > 0) agent.SetDestination(waypoints[0].position);
    }

    void Update()
    {
        if (waypoints.Length == 0 || agent.pathPending) return;
        if (agent.remainingDistance > agent.stoppingDistance + 0.1f) return;

        // Chegando espera um pouco e segue para o proximo
        timer += Time.deltaTime;
        if (timer < waitTime) return;

        timer = 0f;
        current = (current + 1) % waypoints.Length;
        agent.SetDestination(waypoints[current].position);
    }
}