using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject controlsPanel;
    public GameObject upgradesPanel;

    [Header("UI References")]
    public TMP_Text memoryFragmentsText;

    [Header("Scene Settings")]
    public string gameSceneName = "Game";

    void Start()
    {
        // Ensure the game is not paused
        Time.timeScale = 1f;

        // Hide secondary menus
        ClosePanels();

        // Display the saved currency balance
        UpdateMemoryFragments();
    }

    public void PlayGame()
    {
        // Verify that the gameplay scene exists
        if (!Application.CanStreamedLevelBeLoaded(
                gameSceneName))
        {
            Debug.LogError(
                "Game scene is missing from Build Settings."
            );

            return;
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenControls()
    {
        ClosePanels();

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(true);
        }
    }

    public void OpenUpgrades()
    {
        ClosePanels();

        if (upgradesPanel != null)
        {
            upgradesPanel.SetActive(true);
        }

        UpdateMemoryFragments();
    }

    public void ClosePanels()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }

        if (upgradesPanel != null)
        {
            upgradesPanel.SetActive(false);
        }

        UpdateMemoryFragments();
    }

    public void UpdateMemoryFragments()
    {
        if (memoryFragmentsText != null)
        {
            memoryFragmentsText.text =
                "Memory Fragments: " +
                PlayerProgression.MemoryFragments;
        }
    }

    public void ExitGame()
    {
        Debug.Log("Exiting Paladin's Plight.");

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}