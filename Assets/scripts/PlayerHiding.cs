using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHiding : MonoBehaviour
{
    public bool isHidden = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("HideZone"))
        {
            isHidden = true;
            Debug.Log("Player is now hidden.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("HideZone"))
        {
            isHidden = false;
            Debug.Log("Player is no longer hidden.");
        }
    }
}
