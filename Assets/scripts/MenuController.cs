using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Reference to the controls popup panel
    public GameObject controlsPanel;

    // Called when Start button is pressed
    public void OnStartButton()
    {
        // Loads the MainScene and unloads the menu scene
        SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
    }

    // Called when Controls button is pressed
    public void OnControlsButton()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(true);
        }
    }

    // Called when Back button on Controls popup is pressed
    public void OnBackButton()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }
    }

    // Optional: Quit button for standalone builds
    public void OnQuitButton()
    {
        Application.Quit();
        Debug.Log("Game Quit");
    }
}
