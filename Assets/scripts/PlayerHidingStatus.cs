using UnityEngine;

public class PlayerHidingStatus : MonoBehaviour
{
    public bool IsHiding { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("HidingZone"))
        {
            IsHiding = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("HidingZone"))
        {
            IsHiding = false;
        }
    }
}
