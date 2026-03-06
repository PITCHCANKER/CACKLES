using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    private PauseManager pauseManager;

    void Start()
    {
        // Get PauseManager from MainScene
        GameObject pmObject = GameObject.FindObjectOfType<PauseManager>()?.gameObject;
        if (pmObject != null)
            pauseManager = pmObject.GetComponent<PauseManager>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseManager != null)
            {
                pauseManager.ClosePauseMenu();
            }
        }
    }
}
