using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    private bool isPaused = false;
    private string pauseSceneName = "PauseMenuScene";

    [Header("References")]
    public Camera mainGameCamera;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
                OpenPauseMenu();
        }
    }

    void OpenPauseMenu()
    {
        isPaused = true;
        Time.timeScale = 0;

        GameObject fpsPlayer = GameObject.FindWithTag("Player");
        if (fpsPlayer != null)
        {
            Debug.Log("FPS Player found: " + fpsPlayer.name);
            fpsPlayer.SetActive(false);
        }
        else
        {
            Debug.LogError("FPS Player not found! Make sure the root object is tagged 'Player'.");
        }

        if (mainGameCamera != null)
        {
            Debug.Log("Main camera found: " + mainGameCamera.name);
            mainGameCamera.enabled = false;

            // Disable audio listener if attached
            AudioListener listener = mainGameCamera.GetComponent<AudioListener>();
            if (listener) listener.enabled = false;
        }
        else
        {
            Debug.LogWarning("Main camera reference is not assigned in PauseManager!");
        }

        SceneManager.LoadScene(pauseSceneName, LoadSceneMode.Additive);
        SceneManager.sceneLoaded += OnPauseSceneLoaded;
    }

    private void OnPauseSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == pauseSceneName)
        {
            Debug.Log("Pause scene loaded successfully.");
            SceneManager.SetActiveScene(scene);
            SceneManager.sceneLoaded -= OnPauseSceneLoaded;
        }
    }

    public void ClosePauseMenu()
    {
        isPaused = false;
        Time.timeScale = 1;

        GameObject fpsPlayer = GameObject.FindWithTag("Player");
        if (fpsPlayer != null)
        {
            Debug.Log("Re-enabling FPS player: " + fpsPlayer.name);
            fpsPlayer.SetActive(true);
        }

        if (mainGameCamera != null)
        {
            Debug.Log("Re-enabling main camera: " + mainGameCamera.name);
            mainGameCamera.enabled = true;

            // Re-enable audio listener
            AudioListener listener = mainGameCamera.GetComponent<AudioListener>();
            if (listener) listener.enabled = true;
        }

        Scene mainScene = SceneManager.GetSceneByName("MainScene");
        if (mainScene.IsValid())
        {
            SceneManager.SetActiveScene(mainScene);
            Debug.Log("Switched active scene back to MainScene.");
        }

        SceneManager.UnloadSceneAsync(pauseSceneName);
    }
}
