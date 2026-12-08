using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject bossHealthBar;
    public Slider healthSlider;
    public TMP_Text bossNameText;
    public TMP_Text bossHealthText;

    [Header("Boss Reference")]
    public EnemyHealth activeBoss;
    public string bossDisplayName;

    void Start()
    {
        UpdateHealthBar();
    }

    void LateUpdate()
    {
        UpdateHealthBar();
    }

    public void SetBoss(
        EnemyHealth boss,
        string displayName
    )
    {
        activeBoss = boss;
        bossDisplayName = displayName;

        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (bossHealthBar == null ||
            healthSlider == null)
        {
            return;
        }

        // Hide the health bar when no boss is alive
        if (activeBoss == null || activeBoss.IsDead)
        {
            bossHealthBar.SetActive(false);
            return;
        }

        // Display the boss health bar
        if (!bossHealthBar.activeSelf)
        {
            bossHealthBar.SetActive(true);
        }

        // Update the slider
        healthSlider.maxValue = activeBoss.maxHealth;
        healthSlider.value = activeBoss.currentHealth;

        // Display the boss name
        if (bossNameText != null)
        {
            bossNameText.text =
                bossDisplayName.ToUpper();
        }

        // Display current and maximum health
        if (bossHealthText != null)
        {
            bossHealthText.text =
                Mathf.CeilToInt(activeBoss.currentHealth) +
                " / " +
                Mathf.CeilToInt(activeBoss.maxHealth) +
                " HP";
        }
    }

    public void ClearBoss()
    {
        activeBoss = null;
        bossDisplayName = "";

        if (bossHealthBar != null)
        {
            bossHealthBar.SetActive(false);
        }
    }
}