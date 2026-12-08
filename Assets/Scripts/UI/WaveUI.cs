using UnityEngine;
using TMPro;

public class WaveUI : MonoBehaviour
{
    [Header("References")]
    public WaveManager waveManager;

    public TMP_Text waveText;
    public TMP_Text enemiesRemainingText;
    public TMP_Text waveAnnouncementText;

    [Header("Announcement Settings")]
    public float announcementDuration = 2f;

    private float announcementEndTime;
    private bool announcementPermanent;

    void Awake()
    {
        // Hide the placeholder announcement
        if (waveAnnouncementText != null)
        {
            waveAnnouncementText.enabled = false;
        }
    }

    void OnEnable()
    {
        // Listen for announcements from the Wave Manager
        if (waveManager != null)
        {
            waveManager.OnAnnouncement += ShowAnnouncement;
        }
    }

    void OnDisable()
    {
        // Stop listening when disabled
        if (waveManager != null)
        {
            waveManager.OnAnnouncement -= ShowAnnouncement;
        }
    }

    void LateUpdate()
    {
        if (waveManager == null)
            return;

        // Update the current wave number
        if (waveText != null)
        {
            if (waveManager.currentWave == 0)
            {
                waveText.text = "WAVE --";
            }
            else
            {
                waveText.text =
                    "WAVE " + waveManager.currentWave;
            }
        }

        // Update the remaining enemy count
        if (enemiesRemainingText != null)
        {
            enemiesRemainingText.text =
                "Enemies Remaining: " +
                waveManager.enemiesRemaining;
        }

        // Hide temporary announcements
        if (waveAnnouncementText != null &&
            waveAnnouncementText.enabled &&
            !announcementPermanent &&
            Time.time >= announcementEndTime)
        {
            waveAnnouncementText.enabled = false;
        }
    }

    public void ShowAnnouncement(
        string message,
        bool permanent)
    {
        if (waveAnnouncementText == null)
            return;

        // Display the announcement
        waveAnnouncementText.text = message;
        waveAnnouncementText.enabled = true;

        announcementPermanent = permanent;

        announcementEndTime =
            Time.time + announcementDuration;
    }
}