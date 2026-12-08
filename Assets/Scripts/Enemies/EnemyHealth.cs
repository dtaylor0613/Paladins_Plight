using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 30f;
    public float currentHealth;

    [Header("Hit Reaction Settings")]
    public float hitReactionDuration = 0.3f;

    [Header("Boss Settings")]
    public bool isBoss = false;

    [Header("Knockback Settings")]
    public float knockbackSpeed = 5f;
    public float knockbackDuration = 0.15f;

    [Range(0f, 1f)]
    public float knockbackResistance = 0f;

    [Header("Death Settings")]
    public float deathDuration = 0.75f;

    [Header("References")]
    public EnemyMovement enemyMovement;
    public EnemyCombat enemyCombat;
    public Animator animator;
    public Rigidbody2D rb;

    public bool IsDead { get; private set; }
    public bool IsReacting { get; private set; }

    private float hitRecoveryEndTime;

    void Awake()
    {
        currentHealth = maxHealth;

        if (enemyMovement == null)
            enemyMovement = GetComponent<EnemyMovement>();

        if (enemyCombat == null)
            enemyCombat = GetComponent<EnemyCombat>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (IsDead)
            return;

        // End the hit reaction
        if (IsReacting && Time.time >= hitRecoveryEndTime)
        {
            IsReacting = false;

            if (enemyMovement != null)
            {
                enemyMovement.SetMovementLocked(false);
            }
        }
    }

    public void TakeDamage(
        float damage,
        float knockbackDirection = 0f
    )
    {
        if (IsDead || damage <= 0f)
            return;

        // Reduce enemy health
        currentHealth = Mathf.Max(
            currentHealth - damage,
            0f
        );

        Debug.Log(
            gameObject.name +
            " took " + damage +
            " damage. Remaining health: " +
            currentHealth
        );

        // Check for death
        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        // Bosses receive damage without staggering
        // or interrupting their current attacks
        if (isBoss)
            return;

        // General enemies react normally
        PlayHitReaction(knockbackDirection);
    }

    void PlayHitReaction(float direction)
    {
        // Prevent overlapping hit reactions
        if (IsReacting)
            return;

        IsReacting = true;

        // Interrupt the current attack
        if (enemyCombat != null &&
            enemyCombat.IsAttacking)
        {
            enemyCombat.CancelAttack();
        }

        // Calculate knockback after resistance
        float modifiedKnockbackSpeed =
            knockbackSpeed *
            (1f - Mathf.Clamp01(knockbackResistance));

        bool applyKnockback =
            Mathf.Abs(direction) > 0.001f &&
            modifiedKnockbackSpeed > 0f;

        float recoveryDuration = hitReactionDuration;

        if (applyKnockback)
        {
            recoveryDuration = Mathf.Max(
                hitReactionDuration,
                knockbackDuration
            );
        }

        hitRecoveryEndTime =
            Time.time + recoveryDuration;

        // Temporarily lock enemy movement
        if (enemyMovement != null)
        {
            enemyMovement.SetMovementLocked(true);

            if (applyKnockback)
            {
                enemyMovement.ApplyKnockback(
                    Mathf.Sign(direction),
                    modifiedKnockbackSpeed,
                    knockbackDuration
                );
            }
        }

        // Play the hit animation
        if (animator != null)
        {
            animator.SetBool("IsAttacking", false);
            animator.ResetTrigger("Hit");
            animator.SetTrigger("Hit");
        }
    }

    void Die()
    {
        IsDead = true;
        IsReacting = false;

        Debug.Log(gameObject.name + " has died.");

        // Stop enemy combat
        if (enemyCombat != null)
        {
            enemyCombat.CancelAttack();
            enemyCombat.enabled = false;
        }

        // Stop enemy movement
        if (enemyMovement != null)
        {
            enemyMovement.SetMovementLocked(true);
            enemyMovement.enabled = false;
        }

        // Disable physics
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        // Play the death animation
        if (animator != null)
        {
            animator.ResetTrigger("Hit");
            animator.SetBool("IsAttacking", false);
            animator.SetFloat("Speed", 0f);
            animator.SetBool("IsDead", true);

            Destroy(gameObject, deathDuration);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}