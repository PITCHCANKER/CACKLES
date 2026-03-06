using UnityEngine;

public class MonsterResetTrigger : MonoBehaviour
{
    private ResetGameManager resetManager;

    void Start()
    {
        resetManager = FindObjectOfType<ResetGameManager>();
        if (resetManager == null)
        {
            Debug.LogError("ResetGameManager not found in the scene!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            resetManager?.ResetGame();
        }
    }
}
