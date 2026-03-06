using UnityEngine;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenuUI;
    public GameObject controlsPanel;
    public GameObject player; // Player GameObject starts INACTIVE
    public MonoBehaviour[] playerScriptsToEnable; // Player control scripts to enable on start

    public AudioSource menuMusic;
    public AudioSource gameMusic;

    public AudioListener menuAudioListener;

    public GameObject firstSelectedButton; // 👈 Assign your first button here in the Inspector

    private bool gameStarted = false;

    void Start()
    {
        // Show menu UI, hide controls panel
        if (mainMenuUI != null) mainMenuUI.SetActive(true);
        if (controlsPanel != null) controlsPanel.SetActive(false);

        // Play menu music
        if (menuMusic != null) menuMusic.Play();

        // Ensure player GameObject is inactive at start
        if (player != null && player.activeSelf) player.SetActive(false);

        // Disable player control scripts
        if (playerScriptsToEnable != null)
        {
            foreach (var script in playerScriptsToEnable)
            {
                if (script != null) script.enabled = false;
            }
        }

        // Set initial selected button for keyboard/gamepad navigation
        if (firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }

    public void StartGame()
    {
        if (gameStarted) return;
        gameStarted = true;

        if (mainMenuUI != null) mainMenuUI.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(false);

        // Activate player GameObject
        if (player != null && !player.activeSelf) player.SetActive(true);

        // Enable player control scripts
        if (playerScriptsToEnable != null)
        {
            foreach (var script in playerScriptsToEnable)
            {
                if (script != null) script.enabled = true;
            }
        }

        // Stop menu music
        if (menuMusic != null) menuMusic.Stop();

        // Enable and play game music properly
        if (gameMusic != null)
        {
            if (!gameMusic.gameObject.activeInHierarchy)
                gameMusic.gameObject.SetActive(true);

            if (!gameMusic.enabled)
                gameMusic.enabled = true;

            gameMusic.Play();
        }

        // Disable menu AudioListener
        if (menuAudioListener != null) menuAudioListener.enabled = false;

        Debug.Log("Game started!");
    }

    public void ShowControls()
    {
        if (controlsPanel != null)
            controlsPanel.SetActive(true);

        // Optionally set first control UI element selected here
    }

    public void HideControls()
    {
        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        // Return focus to main menu UI
        if (firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit");
    }
}
