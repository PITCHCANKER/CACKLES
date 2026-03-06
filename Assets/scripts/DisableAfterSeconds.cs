using UnityEngine;

public class DisableAfterSeconds : MonoBehaviour
{
    [SerializeField] private float delay = 3f; // Time in seconds before disabling

    private void OnEnable()
    {
        CancelInvoke(); // Cancel any previous invokes (in case it's toggled quickly)
        Invoke(nameof(DisableSelf), delay);
    }

    private void DisableSelf()
    {
        gameObject.SetActive(false);
    }
}
