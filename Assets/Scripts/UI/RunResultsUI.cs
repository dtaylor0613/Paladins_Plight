using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class RunResultsUI : MonoBehaviour
{
    [Header("Statistics Text")]
    public TMP_Text waveReachedText;
    public TMP_Text enemiesDefeatedText;
    public TMP_Text blessingsCollectedText;
    public TMP_Text memoryFragmentsText;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";

    void Start()
    {
        Time.timeScale = 1f;

        DisplayResults();
    }

    void DisplayResults()
    {
        if (waveReachedText != null)
        {
            waveReachedText.text =
                "Wave Reached\n" +
                RunStatistics.WaveReached +
                " / 20";
        }

        if (enemiesDefeatedText != null)
        {
            enemiesDefeatedText.text =
                "Enemies Defeated\n" +
                RunStatistics.EnemiesDefeated;
        }

        if (blessingsCollectedText != null)
        {
            blessingsCollectedText.text =
                "Blessings Collected\n" +
                RunStatistics.BlessingsCollected;
        }

        if (memoryFragmentsText != null)
        {
            memoryFragmentsText.text =
                "Memory Fragments Earned\n" +
                RunStatistics.MemoryFragmentsEarned;
        }
    }

    public void ReturnToMainMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded(
                mainMenuSceneName))
        {
            Debug.LogWarning(
                "The MainMenu scene has not been created " +
                "or registered yet."
            );

            return;
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            mainMenuSceneName
        );
    }
}