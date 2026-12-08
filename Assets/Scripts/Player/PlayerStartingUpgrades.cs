using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PlayerStartingUpgrades : MonoBehaviour
{
    [Header("Player References")]
    public PlayerHealth playerHealth;
    public PlayerCombat playerCombat;

    void Awake()
    {
        if (playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealth>();
        }

        if (playerCombat == null)
        {
            playerCombat = GetComponent<PlayerCombat>();
        }
    }

    void Start()
    {
        // Only apply permanent upgrades in the forest
        if (gameObject.scene.name != "Game")
            return;

        ApplyStartingUpgrades();
    }

    void ApplyStartingUpgrades()
    {
        if (playerHealth == null || playerCombat == null)
        {
            Debug.LogError(
                "PlayerStartingUpgrades is missing references."
            );

            return;
        }

        // Apply permanent attack damage
        playerCombat.attackDamage =
            PlayerProgression.GetStartingStat(
                PermanentUpgrade.AttackPower
            );

        // Apply permanent maximum health
        playerHealth.maxHealth =
            PlayerProgression.GetStartingStat(
                PermanentUpgrade.Health
            );

        // Begin the run at full health
        playerHealth.currentHealth =
            playerHealth.maxHealth;

        // Apply permanent attack speed
        playerCombat.attackSpeedMultiplier =
            PlayerProgression.GetStartingStat(
                PermanentUpgrade.AttackSpeed
            );

        Debug.Log(
            "Permanent starting upgrades applied." +
            "\nAttack Power: " +
            playerCombat.attackDamage +
            "\nHealth: " +
            playerHealth.currentHealth +
            " / " + playerHealth.maxHealth +
            "\nAttack Speed: " +
            playerCombat.attackSpeedMultiplier
        );
    }
}