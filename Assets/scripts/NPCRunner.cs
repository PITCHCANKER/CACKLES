using UnityEngine;
using UnityEngine.AI;

public class NPCRunner : MonoBehaviour
{
    public Transform targetDestination;
    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void OnEnable()
    {
        if (targetDestination != null)
        {
            agent.SetDestination(targetDestination.position);
        }
        else
        {
            Debug.LogWarning("Target destination is not assigned.", this);
        }
    }
}
