using UnityEngine;

public enum PermanentUpgrade
{
    AttackPower,
    Health,
    AttackSpeed
}

public static class PlayerProgression
{
    private const string fragmentsKey =
        "PaladinsPlight.MemoryFragments";

    private const string upgradeKeyPrefix =
        "PaladinsPlight.Upgrade.";

    public const int MaxUpgradeLevel = 10;
    public const int BaseUpgradeCost = 25;

    public const float BaseAttackPower = 10f;
    public const float BaseHealth = 100f;
    public const float BaseAttackSpeed = 1f;

    public const float AttackPowerIncrease = 2f;
    public const float HealthIncrease = 10f;
    public const float AttackSpeedIncrease = 0.05f;

    // Return the player's saved currency
    public static int MemoryFragments
    {
        get
        {
            return PlayerPrefs.GetInt(fragmentsKey, 0);
        }
    }

    // Add earned currency
    public static void AddMemoryFragments(int amount)
    {
        if (amount <= 0)
            return;

        int newTotal = MemoryFragments + amount;

        PlayerPrefs.SetInt(fragmentsKey, newTotal);
        PlayerPrefs.Save();

        Debug.Log(
            "Memory Fragments saved. Total: " + newTotal
        );
    }

    // Spend currency
    public static bool SpendMemoryFragments(int amount)
    {
        if (amount <= 0 ||
            MemoryFragments < amount)
        {
            return false;
        }

        int newTotal = MemoryFragments - amount;

        PlayerPrefs.SetInt(fragmentsKey, newTotal);
        PlayerPrefs.Save();

        return true;
    }

    // Get the saved level of an upgrade
    public static int GetUpgradeLevel(
        PermanentUpgrade upgrade)
    {
        return Mathf.Clamp(
            PlayerPrefs.GetInt(
                upgradeKeyPrefix + upgrade.ToString(),
                0
            ),
            0,
            MaxUpgradeLevel
        );
    }

    // Calculate the cost of the next level
    public static int GetUpgradeCost(
        PermanentUpgrade upgrade)
    {
        int currentLevel = GetUpgradeLevel(upgrade);

        if (currentLevel >= MaxUpgradeLevel)
            return 0;

        return BaseUpgradeCost * (currentLevel + 1);
    }

    // Check whether the player can purchase an upgrade
    public static bool CanPurchaseUpgrade(
        PermanentUpgrade upgrade)
    {
        if (GetUpgradeLevel(upgrade) >= MaxUpgradeLevel)
            return false;

        return MemoryFragments >= GetUpgradeCost(upgrade);
    }

    // Purchase and permanently save an upgrade
    public static bool PurchaseUpgrade(
        PermanentUpgrade upgrade)
    {
        if (!CanPurchaseUpgrade(upgrade))
            return false;

        int currentLevel = GetUpgradeLevel(upgrade);
        int cost = GetUpgradeCost(upgrade);

        // Deduct the currency
        PlayerPrefs.SetInt(
            fragmentsKey,
            MemoryFragments - cost
        );

        // Save the new upgrade level
        PlayerPrefs.SetInt(
            upgradeKeyPrefix + upgrade.ToString(),
            currentLevel + 1
        );

        PlayerPrefs.Save();

        Debug.Log(
            upgrade + " upgraded to Level " +
            (currentLevel + 1)
        );

        return true;
    }

    // Calculate the stat provided by an upgrade level
    public static float GetStatAtLevel(
        PermanentUpgrade upgrade,
        int level)
    {
        level = Mathf.Clamp(
            level,
            0,
            MaxUpgradeLevel
        );

        switch (upgrade)
        {
            case PermanentUpgrade.AttackPower:
                return BaseAttackPower +
                       AttackPowerIncrease * level;

            case PermanentUpgrade.Health:
                return BaseHealth +
                       HealthIncrease * level;

            case PermanentUpgrade.AttackSpeed:
                return BaseAttackSpeed +
                       AttackSpeedIncrease * level;

            default:
                return 0f;
        }
    }

    // Return the player's current permanent starting stat
    public static float GetStartingStat(
        PermanentUpgrade upgrade)
    {
        return GetStatAtLevel(
            upgrade,
            GetUpgradeLevel(upgrade)
        );
    }
}