using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject lantern; // assign your lantern UI object here

    [Header("Chase Settings")]
    public float chaseRadius = 10f;
    public float minSpeed = 2f;
    public float maxSpeed = 5f;
    public float speedChangeInterval = 3f;

    [Header("Wandering Settings")]
    public float wanderRadius = 15f;
    public float wanderDelay = 5f;

    [Header("Line of Sight Settings")]
    public float fieldOfView = 90f;
    public float viewDistance = 10f;
    public LayerMask viewObstructionMask;

    [Header("Idle Orientation")]
    public Vector3 idleEulerAngles = Vector3.zero;
    public bool useCustomIdleRotation = true;

    [Header("Lantern Effect")]
    public float lanternSpeedMultiplier = 2f; // multiplier when lantern is active

    private NavMeshAgent agent;
    private bool isChasing = false;
    private float currentSpeed;
    private float wanderTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        StartCoroutine(ChangeSpeedRoutine());

        if (useCustomIdleRotation)
            transform.rotation = Quaternion.Euler(idleEulerAngles);

        wanderTimer = wanderDelay;
    }

    void Update()
    {
        if (player == null || agent == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (IsPlayerHiding())
        {
            if (isChasing)
            {
                isChasing = false;
                agent.ResetPath();
                Debug.Log("Player is hiding. Enemy stops chasing.");
            }
            Wander();
            return;
        }

        if (!isChasing && distance <= chaseRadius && CanSeePlayer())
        {
            isChasing = true;
            Debug.Log("Enemy started chasing.");
        }

        if (isChasing)
        {
            if (distance > chaseRadius)
            {
                isChasing = false;
                agent.ResetPath();
                Debug.Log("Enemy lost player. Back to wandering.");
                return;
            }

            ChasePlayer();
        }
        else
        {
            Wander();
        }
    }

    // Calculates current speed depending on lantern state
    private float GetAdjustedSpeed()
    {
        float speed = currentSpeed;
        if (lantern != null && lantern.activeInHierarchy)
            speed *= lanternSpeedMultiplier;

        return speed;
    }

    void ChasePlayer()
    {
        agent.speed = GetAdjustedSpeed();
        agent.SetDestination(player.position);

        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;
        if (dir != Vector3.zero)
        {
            Quaternion look = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 5f);
        }
    }

    void Wander()
    {
        if (agent == null) return;

        wanderTimer -= Time.deltaTime;

        if (!agent.pathPending && agent.remainingDistance < 0.5f && wanderTimer <= 0f)
        {
            Vector3 wanderPoint = GetValidWanderPoint(transform.position, wanderRadius);
            if (wanderPoint != Vector3.zero)
            {
                agent.speed = GetAdjustedSpeed();
                agent.SetDestination(wanderPoint);
            }
            wanderTimer = wanderDelay;
        }
    }

    Vector3 GetValidWanderPoint(Vector3 origin, float radius)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 randomDir = Random.insideUnitSphere * radius;
            randomDir.y = 0;
            Vector3 potentialPos = origin + randomDir;

            if (NavMesh.SamplePosition(potentialPos, out NavMeshHit hit, radius, NavMesh.AllAreas))
            {
                NavMeshPath path = new NavMeshPath();
                agent.CalculatePath(hit.position, path);
                if (path.status == NavMeshPathStatus.PathComplete)
                    return hit.position;
            }
        }

        return Vector3.zero;
    }

    bool CanSeePlayer()
    {
        Vector3 dirToPlayer = player.position - transform.position;
        float angle = Vector3.Angle(transform.forward, dirToPlayer);

        if (angle <= fieldOfView / 2f && dirToPlayer.magnitude <= viewDistance)
        {
            if (!Physics.Raycast(transform.position + Vector3.up, dirToPlayer.normalized, out RaycastHit hit, viewDistance, viewObstructionMask))
                return true;
        }

        return false;
    }

    bool IsPlayerHiding()
    {
        Collider[] colliders = Physics.OverlapSphere(player.position, 0.5f);
        foreach (var col in colliders)
        {
            if (col.CompareTag("HidingSpot"))
                return true;
        }
        return false;
    }

    IEnumerator ChangeSpeedRoutine()
    {
        while (true)
        {
            currentSpeed = Random.Range(minSpeed, maxSpeed);
            yield return new WaitForSeconds(speedChangeInterval);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRadius);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, wanderRadius);

        Gizmos.color = Color.yellow;
        Vector3 forward = transform.forward * viewDistance;
        Vector3 left = Quaternion.Euler(0, -fieldOfView / 2f, 0) * forward;
        Vector3 right = Quaternion.Euler(0, fieldOfView / 2f, 0) * forward;

        Gizmos.DrawLine(transform.position + Vector3.up, transform.position + left + Vector3.up);
        Gizmos.DrawLine(transform.position + Vector3.up, transform.position + right + Vector3.up);
    }
}
