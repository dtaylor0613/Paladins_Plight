using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackDamage = 10f;
    public float attackDuration = 0.9f;
    public float attackCooldown = 1.5f;

    [Header("Attack Hitbox")]
    public Transform attackPoint;
    public Vector2 attackSize = new Vector2(1.5f, 1.2f);

    [Header("References")]
    public EnemyMovement enemyMovement;
    public EnemyHealth enemyHealth;
    public Animator animator;

    public bool IsAttacking { get; private set; }

    private float attackEndTime;
    private float nextAttackTime;
    private bool hasPerformedHit;

    void Awake()
    {
        if (enemyMovement == null)
            enemyMovement = GetComponent<EnemyMovement>();

        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // Prevent attacks while dead or reacting to damage
        if (enemyHealth != null &&
            (enemyHealth.IsDead || enemyHealth.IsReacting))
        {
            return;
        }

        // Check whether the player is dead
        if (enemyMovement.player != null)
        {
            PlayerHealth playerHealth =
                enemyMovement.player.GetComponent<PlayerHealth>();

            if (playerHealth != null && playerHealth.IsDead)
            {
                CancelAttack();

                enemyMovement.SetMovementLocked(true);

                return;
            }
        }

        // Finish the current attack
        if (IsAttacking && Time.time >= attackEndTime)
        {
            EndAttack();
        }

        // Start attacking if the player is within range
        if (!IsAttacking &&
            enemyMovement.IsPlayerDetected &&
            enemyMovement.IsInAttackRange &&
            Time.time >= nextAttackTime)
        {
            StartAttack();
        }
    }

    void StartAttack()
    {
        IsAttacking = true;
        hasPerformedHit = false;

        attackEndTime =
            Time.time + attackDuration;

        enemyMovement.SetMovementLocked(true);

        animator.SetBool("IsAttacking", true);
    }

    void EndAttack()
    {
        IsAttacking = false;

        nextAttackTime =
            Time.time + attackCooldown;

        enemyMovement.SetMovementLocked(false);

        animator.SetBool("IsAttacking", false);
    }

    public void CancelAttack()
    {
        IsAttacking = false;
        hasPerformedHit = true;

        if (animator != null)
        {
            animator.SetBool("IsAttacking", false);
        }
    }

    Vector2 GetAttackPosition()
    {
        EnemyMovement movement = enemyMovement;

        if (movement == null)
            movement = GetComponent<EnemyMovement>();

        Vector3 offset = transform.InverseTransformPoint(
            attackPoint.position
        );

        float direction = movement != null
            ? movement.FacingDirection
            : -1f;

        offset.x = Mathf.Abs(offset.x) * direction;

        return transform.TransformPoint(offset);
    }

    // Called by the attack animation event
    public void PerformAttackHit()
    {
        if (!isActiveAndEnabled ||
            !IsAttacking ||
            hasPerformedHit ||
            attackPoint == null)
        {
            return;
        }

        if (enemyHealth != null && enemyHealth.IsDead)
            return;

        hasPerformedHit = true;

        Collider2D[] hitObjects = Physics2D.OverlapBoxAll(
            GetAttackPosition(),
            attackSize,
            0f
        );

        foreach (Collider2D hitObject in hitObjects)
        {
            PlayerHealth playerHealth =
                hitObject.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null &&
                !playerHealth.IsDead)
            {
                // Calculate direction away from enemy
                float direction =
                    playerHealth.transform.position.x -
                    transform.position.x;

                if (Mathf.Abs(direction) < 0.001f)
                {
                    direction =
                        enemyMovement.FacingDirection;
                }

                // Deal damage and apply knockback
                playerHealth.TakeDamage(
                    attackDamage,
                    Mathf.Sign(direction)
                );

                break;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.yellow;

        Gizmos.DrawWireCube(
            GetAttackPosition(),
            new Vector3(
                attackSize.x,
                attackSize.y,
                0f
            )
        );
    }
}