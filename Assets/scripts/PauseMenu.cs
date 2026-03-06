using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI; // Assign your Panel here
    public GameObject player;
    public GameObject[] enemies;   // Assign all enemy objects in Inspector
    public TextMeshProUGUI[] menuOptions; // Assign Resume, Quit texts here

    [Header("Audio")]
    public AudioSource audioSource; // Single AudioSource to play SFX
    public AudioClip pauseOpenSFX;
    public AudioClip navigateSFX;
    public AudioClip selectSFX;

    private int selectedIndex = 0;
    private bool isPaused = false;

    // Tracks which enemies were active before pause
    private List<GameObject> enemiesThatWereActive = new List<GameObject>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }

        if (isPaused)
        {
            if (Input.GetKeyDown(KeyCode.W))
                ChangeSelection(-1);
            else if (Input.GetKeyDown(KeyCode.S))
                ChangeSelection(1);
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
                ActivateSelection();
        }
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        // Disable player
        if (player != null) player.SetActive(false);

        // Store and disable only active enemies
        enemiesThatWereActive.Clear();
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null && enemy.activeInHierarchy)
            {
                enemiesThatWereActive.Add(enemy);
                enemy.SetActive(false);
            }
        }

        UpdateMenuHighlight();

        // Play pause open sound
        if (audioSource != null && pauseOpenSFX != null)
            audioSource.PlayOneShot(pauseOpenSFX);
    }

    void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        // Enable player
        if (player != null) player.SetActive(true);

        // Only re-enable enemies that were active before pause
        foreach (GameObject enemy in enemiesThatWereActive)
        {
            if (enemy != null) enemy.SetActive(true);
        }

        enemiesThatWereActive.Clear();
    }

    void ChangeSelection(int change)
    {
        selectedIndex = (selectedIndex + change + menuOptions.Length) % menuOptions.Length;
        UpdateMenuHighlight();

        // Play navigate sound
        if (audioSource != null && navigateSFX != null)
            audioSource.PlayOneShot(navigateSFX);
    }

    void UpdateMenuHighlight()
    {
        for (int i = 0; i < menuOptions.Length; i++)
        {
            menuOptions[i].color = (i == selectedIndex) ? Color.yellow : Color.white;
        }
    }

    void ActivateSelection()
    {
        // Play select sound
        if (audioSource != null && selectSFX != null)
            audioSource.PlayOneShot(selectSFX);

        if (selectedIndex == 0) // Resume
            Resume();
        else if (selectedIndex == 1) // Quit
            QuitToMenu();
    }

    void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // Change to your menu scene name
    }
}
