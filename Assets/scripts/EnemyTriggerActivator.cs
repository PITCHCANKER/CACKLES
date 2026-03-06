using UnityEngine;

public class EnemyTriggerActivator : MonoBehaviour
{
    [Header("Specific Enemy")]
    public GameObject enemyToTrigger;  // Assign the exact enemy GameObject in the inspector

    [Header("Objects To Activate")]
    public GameObject[] objectsToActivate;

    [Header("Objects To Deactivate")]
    public GameObject[] objectsToDeactivate;

    [Header("Objects To Toggle")]
    public GameObject[] objectsToToggle;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        // Check if the colliding object is the assigned enemy
        if (other.gameObject == enemyToTrigger)
        {
            // Activate objects
            if (objectsToActivate != null)
            {
                foreach (var go in objectsToActivate)
                    if (go != null)
                        go.SetActive(true);
            }

            // Deactivate objects
            if (objectsToDeactivate != null)
            {
                foreach (var go in objectsToDeactivate)
                    if (go != null)
                        go.SetActive(false);
            }

            // Toggle objects (flip active state)
            if (objectsToToggle != null)
            {
                foreach (var go in objectsToToggle)
                    if (go != null)
                        go.SetActive(!go.activeSelf);
            }

            // Disable this trigger object itself
            gameObject.SetActive(false);

            triggered = true;
        }
    }
}
