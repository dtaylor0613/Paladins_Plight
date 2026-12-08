using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradesUI : MonoBehaviour
{
    [System.Serializable]
    public class UpgradeCard
    {
        public TMP_Text levelText;
        public TMP_Text statText;
        public Button purchaseButton;
        public TMP_Text purchaseButtonText;
    }

    [Header("UI References")]
    public TMP_Text memoryFragmentsText;
    public MainMenuManager mainMenuManager;

    [Header("Upgrade Cards")]
    public UpgradeCard attackPowerCard;
    public UpgradeCard healthCard;
    public UpgradeCard attackSpeedCard;

    void OnEnable()
    {
        RefreshUI();
    }

    // Purchase Attack Power
    public void PurchaseAttackPower()
    {
        PlayerProgression.PurchaseUpgrade(
            PermanentUpgrade.AttackPower
        );

        RefreshUI();
    }

    // Purchase Health
    public void PurchaseHealth()
    {
        PlayerProgression.PurchaseUpgrade(
            PermanentUpgrade.Health
        );

        RefreshUI();
    }

    // Purchase Attack Speed
    public void PurchaseAttackSpeed()
    {
        PlayerProgression.PurchaseUpgrade(
            PermanentUpgrade.AttackSpeed
        );

        RefreshUI();
    }

    // Refresh the entire upgrades menu
    public void RefreshUI()
    {
        if (memoryFragmentsText != null)
        {
            memoryFragmentsText.text =
                "Memory Fragments: " +
                PlayerProgression.MemoryFragments;
        }

        UpdateCard(
            attackPowerCard,
            PermanentUpgrade.AttackPower
        );

        UpdateCard(
            healthCard,
            PermanentUpgrade.Health
        );

        UpdateCard(
            attackSpeedCard,
            PermanentUpgrade.AttackSpeed
        );

        // Also update the main menu currency counter
        if (mainMenuManager != null)
        {
            mainMenuManager.UpdateMemoryFragments();
        }
    }

    // Update an individual upgrade card
    void UpdateCard(
        UpgradeCard card,
        PermanentUpgrade upgrade)
    {
        if (card == null)
            return;

        int level =
            PlayerProgression.GetUpgradeLevel(upgrade);

        int maxLevel =
            PlayerProgression.MaxUpgradeLevel;

        int cost =
            PlayerProgression.GetUpgradeCost(upgrade);

        bool isMaxLevel = level >= maxLevel;

        float currentStat =
            PlayerProgression.GetStatAtLevel(
                upgrade,
                level
            );

        float nextStat =
            PlayerProgression.GetStatAtLevel(
                upgrade,
                level + 1
            );

        // Display the current level
        if (card.levelText != null)
        {
            card.levelText.text =
                "Level " + level + " / " + maxLevel;
        }

        // Display the current and next starting stats
        if (card.statText != null)
        {
            string currentValue =
                FormatStat(upgrade, currentStat);

            string nextValue =
                FormatStat(upgrade, nextStat);

            if (isMaxLevel)
            {
                card.statText.text = currentValue;
            }
            else
            {
                card.statText.text =
                    currentValue + " → " + nextValue;
            }
        }

        // Update the purchase button text
        if (card.purchaseButtonText != null)
        {
            if (isMaxLevel)
            {
                card.purchaseButtonText.text =
                    "MAX LEVEL";
            }
            else
            {
                card.purchaseButtonText.text =
                    "UPGRADE: " + cost;
            }
        }

        // Disable purchases when unaffordable or maxed
        if (card.purchaseButton != null)
        {
            card.purchaseButton.interactable =
                PlayerProgression.CanPurchaseUpgrade(
                    upgrade
                );
        }
    }

    // Format each stat for the interface
    string FormatStat(
        PermanentUpgrade upgrade,
        float value)
    {
        if (upgrade == PermanentUpgrade.AttackSpeed)
        {
            return value.ToString("F2") + "×";
        }

        return value.ToString("F0");
    }
}