using UnityEngine;

public class ObjectInteractor : MonoBehaviour
{
    [Header("Objects to Modify")]
    [SerializeField] private GameObject[] objectsToEnable;
    [SerializeField] private GameObject[] objectsToDisable;

    [Header("Interaction Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float interactionDistance = 3f;

    [Header("Icon Settings")]
    [SerializeField] private Transform iconTransform; // Assign a child object as the interaction icon
    [SerializeField] private float iconRotationSpeed = 100f;

    private bool isPlayerNearby = false;

    void Start()
    {
        if (player == null)
            Debug.LogError("Player object is not assigned! Please assign it in the Inspector.");

        if (iconTransform == null)
            Debug.LogError("Icon Transform is not assigned! Please assign a child object in the Inspector.");
        else
            iconTransform.gameObject.SetActive(false); // Ensure it's initially hidden
    }

    void Update()
    {
        if (player == null || iconTransform == null) return;

        float distance = Vector3.Distance(player.position, transform.position);
        bool shouldShowIcon = distance <= interactionDistance;

        if (shouldShowIcon && !isPlayerNearby)
        {
            isPlayerNearby = true;
            ShowInteractionIcon();
        }
        else if (!shouldShowIcon && isPlayerNearby)
        {
            isPlayerNearby = false;
            HideInteractionIcon();
        }

        // Rotate the icon if it's assigned and active
        if (iconTransform.gameObject.activeSelf)
        {
            iconTransform.Rotate(Vector3.forward * iconRotationSpeed * Time.deltaTime);
        }

        // Check for interaction
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    void ShowInteractionIcon()
    {
        if (iconTransform != null)
        {
            iconTransform.gameObject.SetActive(true);
        }
    }

    void HideInteractionIcon()
    {
        if (iconTransform != null)
        {
            iconTransform.gameObject.SetActive(false);
        }
    }

    void Interact()
    {
        Debug.Log("Interaction triggered!");

        // Enable selected objects
        foreach (GameObject obj in objectsToEnable)
        {
            if (obj != null)
            {
                obj.SetActive(true);
                Debug.Log("Enabled: " + obj.name);
            }
        }

        // Disable selected objects
        foreach (GameObject obj in objectsToDisable)
        {
            if (obj != null)
            {
                obj.SetActive(false);
                Debug.Log("Disabled: " + obj.name);
            }
        }

        HideInteractionIcon(); // Hide icon after interaction
    }
}
