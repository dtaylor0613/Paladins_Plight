using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Hit Reaction Settings")]
    public float hitRecoveryDuration = 0.3f;
    public float invincibilityDuration = 1f;

    [Header("Knockback Settings")]
    public float knockbackSpeed = 4f;
    public float knockbackDuration = 0.15f;

    [Header("Dash Settings")]
    public bool invincibleWhileDashing = true;

    [Header("References")]
    public PlayerMovement playerMovement;
    public PlayerCombat playerCombat;
    public Rigidbody2D rb;
    public Animator animator;

    public bool IsDead { get; private set; }
    public bool IsHurt { get; private set; }

    private float recoveryEndTime;
    private float invincibilityEndTime;
    private float knockbackEndTime;
    private float knockbackVelocity;

    public bool IsInvincible
    {
        get
        {
            return IsHurt ||
                   Time.time < invincibilityEndTime ||
                   (invincibleWhileDashing &&
                    playerMovement != null &&
                    playerMovement.IsDashing);
        }
    }

    public float KnockbackVelocity
    {
        get
        {
            if (Time.time < knockbackEndTime)
                return knockbackVelocity;

            return 0f;
        }
    }

    void Awake()
    {
        currentHealth = maxHealth;

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (playerCombat == null)
            playerCombat = GetComponent<PlayerCombat>();

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (IsDead)
            return;

        // Finish hit recovery
        if (IsHurt && Time.time >= recoveryEndTime)
        {
            IsHurt = false;

            animator.SetBool("IsHurt", false);
        }
    }

    public void TakeDamage(
        float damage,
        float knockbackDirection = 0f)
    {
        // Prevent damage while dead or invincible
        if (IsDead || IsInvincible || damage <= 0f)
            return;

        currentHealth = Mathf.Max(
            currentHealth - damage,
            0f
        );

        Debug.Log(
            "Player took " + damage +
            " damage. Remaining health: " +
            currentHealth
        );

        // Check for death
        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        PlayHitReaction(knockbackDirection);
    }

    void PlayHitReaction(float direction)
    {
        IsHurt = true;

        // Set recovery and invincibility timers
        recoveryEndTime = Time.time +
            Mathf.Max(
                hitRecoveryDuration,
                knockbackDuration
            );

        invincibilityEndTime =
            Time.time + invincibilityDuration;

        // Cancel the player's current attack
        if (playerCombat != null)
            playerCombat.CancelAttack();

        // Cancel the dash if dash immunity is disabled
        if (playerMovement != null)
            playerMovement.CancelDash();

        // Calculate knockback
        knockbackVelocity = 0f;

        if (Mathf.Abs(direction) > 0.001f)
        {
            knockbackVelocity =
                Mathf.Sign(direction) * knockbackSpeed;
        }

        knockbackEndTime =
            Time.time + knockbackDuration;

        // Apply initial knockback
        rb.velocity = new Vector2(
            KnockbackVelocity,
            rb.velocity.y
        );

        // Play the hit animation
        animator.SetFloat("Speed", 0f);
        animator.SetBool("IsAttacking", false);
        animator.SetBool("IsDashing", false);
        animator.SetBool("IsHurt", true);
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(
            currentHealth + amount,
            maxHealth
        );
    }

    void Die()
    {
        IsDead = true;
        IsHurt = false;

        Debug.Log("The player has died.");

        // Cancel and disable combat
        if (playerCombat != null)
        {
            playerCombat.CancelAttack();
            playerCombat.enabled = false;
        }

        // Cancel and disable movement
        if (playerMovement != null)
        {
            playerMovement.CancelDash();
            playerMovement.enabled = false;
        }

        // Stop horizontal movement
        rb.velocity = new Vector2(
            0f,
            rb.velocity.y
        );

        // Reset other animation parameters
        animator.SetFloat("Speed", 0f);
        animator.SetBool("IsAttacking", false);
        animator.SetBool("IsDashing", false);
        animator.SetBool("IsHurt", false);

        // Play the death animation
        animator.SetBool("IsDead", true);
    }
}