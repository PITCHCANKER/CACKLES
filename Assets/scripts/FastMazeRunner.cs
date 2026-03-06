using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class FastMazeRunner : MonoBehaviour
{
    [Header("Movement Settings")]
    public float wanderRadius = 30f;            // How far to pick random points
    public float wanderInterval = 2f;           // How often to pick new destination
    public float stuckCheckTime = 2f;           // Time before we decide we're stuck

    [Header("Waypoints (Optional)")]
    public List<Transform> waypoints;           // Assign in Inspector (drag some empty GameObjects)

    [Header("Maze Settings")]
    public Vector3 mazeCenter = Vector3.zero;   // Rough center of your maze
    public float mazeRadius = 50f;              // Big enough to cover whole maze

    private NavMeshAgent agent;
    private float timer;
    private Vector3 lastPosition;
    private float stuckTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        PickNewDestination();
        lastPosition = transform.position;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Periodically pick a new destination
        if (timer >= wanderInterval || agent.remainingDistance < 0.5f)
        {
            PickNewDestination();
            timer = 0f;
        }

        CheckIfStuck();
    }

    void PickNewDestination()
    {
        bool found = false;

        // 20% chance: pick random waypoint if available
        if (waypoints != null && waypoints.Count > 0 && Random.value < 0.2f)
        {
            Transform randomWaypoint = waypoints[Random.Range(0, waypoints.Count)];
            agent.SetDestination(randomWaypoint.position);
            found = true;
        }
        else
        {
            // 80% chance: pick random NavMesh point near current position
            Vector3 newPos;
            if (RandomPoint(transform.position, wanderRadius, out newPos))
            {
                agent.SetDestination(newPos);
                found = true;
            }
        }

        // Fallback: truly random point anywhere in maze
        if (!found)
        {
            Vector3 newPos;
            if (RandomPoint(mazeCenter, mazeRadius, out newPos))
            {
                agent.SetDestination(newPos);
            }
        }
    }

    bool RandomPoint(Vector3 center, float radius, out Vector3 result)
    {
        for (int i = 0; i < 30; i++)
        {
            Vector3 randomPos = center + Random.insideUnitSphere * radius;
            randomPos.y = center.y; // Keep on same level
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPos, out hit, 2.0f, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }
        result = center;
        return false;
    }

    void CheckIfStuck()
    {
        if (Vector3.Distance(transform.position, lastPosition) < 0.5f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer > stuckCheckTime)
            {
                // Force jump to a new distant position
                Vector3 newPos;
                if (RandomPoint(mazeCenter, mazeRadius, out newPos))
                {
                    agent.SetDestination(newPos);
                }
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
        lastPosition = transform.position;
    }
}
