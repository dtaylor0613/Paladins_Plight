using UnityEngine;

public class PlayerPowerUps : MonoBehaviour
{
    [Header("References")]
    public PowerUpManager powerUpManager;
    public PlayerMovement playerMovement;
    public PlayerCombat playerCombat;
    public PlayerHealth playerHealth;

    [Header("Power-Up Information")]
    public int powerUpsCollected = 0;

    void Awake()
    {
        if (playerMovement == null)
        {
            playerMovement =
                GetComponent<PlayerMovement>();
        }

        if (playerCombat == null)
        {
            playerCombat =
                GetComponent<PlayerCombat>();
        }

        if (playerHealth == null)
        {
            playerHealth =
                GetComponent<PlayerHealth>();
        }
    }

    void OnEnable()
    {
        if (powerUpManager != null)
        {
            powerUpManager.OnPowerUpSelected +=
                ApplyPowerUp;
        }
    }

    void OnDisable()
    {
        if (powerUpManager != null)
        {
            powerUpManager.OnPowerUpSelected -=
                ApplyPowerUp;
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

        float percentage =
            powerUp.effectAmount / 100f;

        switch (powerUp.powerUpType)
        {
            // Increase attack damage
            case PowerUpType.AttackDamage:

                playerCombat.attackDamage *=
                    1f + percentage;

                break;

            // Increase maximum health
            case PowerUpType.MaxHealth:

                playerHealth.maxHealth +=
                    powerUp.effectAmount;

                playerHealth.Heal(
                    powerUp.effectAmount
                );

                break;

            // Increase movement speed
            case PowerUpType.MovementSpeed:

                playerMovement.moveSpeed *=
                    1f + percentage;

                break;

            // Increase attack speed
            case PowerUpType.AttackSpeed:

                playerCombat.attackSpeedMultiplier *=
                    1f + percentage;

                break;

            // Restore health
            case PowerUpType.Heal:

                playerHealth.Heal(
                    powerUp.effectAmount
                );

                break;

            // Reduce dash cooldown
            case PowerUpType.DashCooldown:

                playerMovement.dashCooldown *=
                    1f - Mathf.Clamp01(percentage);

                break;

            // Unlock or strengthen automatic fireballs
            case PowerUpType.Fireball:

                RunStatistics.RecordFireballBlessing(
                    powerUp.effectAmount
                );

                break;
        }

        powerUpsCollected++;

        Debug.Log(
            "Blessing collected: " +
            powerUp.powerUpName +
            "\nTotal Blessings: " +
            powerUpsCollected
        );
    }
}