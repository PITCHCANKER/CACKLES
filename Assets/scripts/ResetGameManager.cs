using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetGameManager : MonoBehaviour
{
    [Tooltip("Optional delay before resetting the game (e.g. to allow a death animation)")]
    public float resetDelay = 0f;

    [Tooltip("Optional: Name of the Menu UI overlay to re-enable on reset (if used)")]
    public string menuUIName = "MainMenuUI";

    public void ResetGame()
    {
        if (resetDelay > 0f)
        {
            Invoke(nameof(ReloadScene), resetDelay);
        }
        else
        {
            ReloadScene();
        }
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Optional: re-enable overlay menu after reset if using a persistent menu
    private void OnEnable()
    {
        if (!string.IsNullOrEmpty(menuUIName))
        {
            GameObject menuUI = GameObject.Find(menuUIName);
            if (menuUI != null)
            {
                menuUI.SetActive(true);
            }
        }
    }
}
