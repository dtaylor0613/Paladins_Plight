using UnityEngine;

public class PlayerPowerUps : MonoBehaviour
{
    [Header("References")]
    public PowerUpManager powerUpManager;
    public PlayerMovement playerMovement;
    public PlayerCombat playerCombat;
    public PlayerHealth playerHealth;

    [Header("Run Statistics")]
    public int powerUpsCollected = 0;

    void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (playerCombat == null)
            playerCombat = GetComponent<PlayerCombat>();

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();
    }

    void OnEnable()
    {
        if (powerUpManager != null)
        {
            powerUpManager.OnPowerUpSelected += ApplyPowerUp;
        }
    }

    void OnDisable()
    {
        if (powerUpManager != null)
        {
            powerUpManager.OnPowerUpSelected -= ApplyPowerUp;
        }
    }

    public void ApplyPowerUp(PowerUpData powerUp)
    {
        if (powerUp == null ||
            playerHealth == null ||
            playerHealth.IsDead)
        {
            return;
        }

        float amount = powerUp.effectAmount;
        float percentage = amount / 100f;

        switch (powerUp.powerUpType)
        {
            case PowerUpType.AttackDamage:

                playerCombat.attackDamage *=
                    1f + percentage;

                Debug.Log(
                    "Attack Damage: " +
                    playerCombat.attackDamage
                );

                break;

            case PowerUpType.MaxHealth:

                playerHealth.maxHealth += amount;
                playerHealth.Heal(amount);

                Debug.Log(
                    "Maximum Health: " +
                    playerHealth.maxHealth
                );

                break;

            case PowerUpType.MovementSpeed:

                playerMovement.moveSpeed *=
                    1f + percentage;

                Debug.Log(
                    "Movement Speed: " +
                    playerMovement.moveSpeed
                );

                break;

            case PowerUpType.AttackSpeed:

                playerCombat.attackSpeedMultiplier *=
                    1f + percentage;

                Debug.Log(
                    "Attack Speed Multiplier: " +
                    playerCombat.attackSpeedMultiplier
                );

                break;

            case PowerUpType.Heal:

                playerHealth.Heal(amount);

                Debug.Log(
                    "Current Health: " +
                    playerHealth.currentHealth
                );

                break;

            case PowerUpType.DashCooldown:

                playerMovement.dashCooldown *=
                    1f - Mathf.Clamp01(percentage);

                Debug.Log(
                    "Dash Cooldown: " +
                    playerMovement.dashCooldown
                );

                break;
        }

        powerUpsCollected++;

        Debug.Log(
            "Power-Up Applied: " +
            powerUp.powerUpName +
            " | Total Collected: " +
            powerUpsCollected
        );
    }
}