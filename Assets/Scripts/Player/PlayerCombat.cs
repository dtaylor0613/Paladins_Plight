using UnityEngine;
using System.Collections.Generic;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackDamage = 10f;
    public float attackDuration = 0.5f;
    public float attackCooldown = 0.5f;
    public float attackSpeedMultiplier = 1f;

    [Header("Attack Hitbox")]
    public Transform attackPoint;
    public Vector2 attackSize = new Vector2(1.2f, 1f);
    public LayerMask enemyLayer;

    [Header("References")]
    public PlayerMovement playerMovement;
    public PlayerHealth playerHealth;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public bool IsAttacking { get; private set; }

    private float attackEndTime;
    private float nextAttackTime;
    private bool hasPerformedHit;

    void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (spriteRenderer == null)
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        // Prevent attacking while dead or hurt
        if (playerHealth != null &&
            (playerHealth.IsDead || playerHealth.IsHurt))
        {
            if (IsAttacking)
                CancelAttack();

            return;
        }

        // Prevent attack input while the game is paused
        if (Time.timeScale == 0f)
            return;

        // End the current attack
        if (IsAttacking && Time.time >= attackEndTime)
        {
            IsAttacking = false;

            animator.SetBool("IsAttacking", false);

            return;
        }

        // Start a new attack
        if (Input.GetMouseButtonDown(0) &&
            !IsAttacking &&
            playerMovement.IsGrounded &&
            !playerMovement.IsDashing &&
            Time.time >= nextAttackTime)
        {
            StartAttack();
        }
    }

    void StartAttack()
    {
        IsAttacking = true;
        hasPerformedHit = false;

        // Calculate the upgraded attack speed
        float currentAttackSpeed =
            Mathf.Max(0.01f, attackSpeedMultiplier);

        // Calculate the upgraded attack duration
        float modifiedDuration =
            attackDuration / currentAttackSpeed;

        // Calculate the upgraded attack cooldown
        float modifiedCooldown =
            attackCooldown / currentAttackSpeed;

        attackEndTime =
            Time.time + modifiedDuration;

        nextAttackTime =
            Time.time + Mathf.Max(
                modifiedDuration,
                modifiedCooldown
            );

        // Synchronize animation speed with attack speed
        animator.SetFloat(
            "AttackSpeed",
            currentAttackSpeed
        );

        animator.SetBool("IsAttacking", true);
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
        Vector3 offset =
            transform.InverseTransformPoint(
                attackPoint.position
            );

        SpriteRenderer currentRenderer = spriteRenderer;

        if (currentRenderer == null)
        {
            currentRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        // Mirror the attack hitbox when facing left
        if (currentRenderer != null &&
            currentRenderer.flipX)
        {
            offset.x = -offset.x;
        }

        return transform.TransformPoint(offset);
    }

    public void PerformAttackHit()
    {
        if (!isActiveAndEnabled ||
            !IsAttacking ||
            hasPerformedHit ||
            attackPoint == null)
        {
            return;
        }

        if (playerHealth != null &&
            (playerHealth.IsDead || playerHealth.IsHurt))
        {
            return;
        }

        hasPerformedHit = true;

        // Detect enemies inside the attack hitbox
        Collider2D[] hitEnemies =
            Physics2D.OverlapBoxAll(
                GetAttackPosition(),
                attackSize,
                0f,
                enemyLayer
            );

        // Prevent damaging an enemy multiple times
        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth =
                enemy.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null &&
                damagedEnemies.Add(enemyHealth))
            {
                float direction =
                    enemyHealth.transform.position.x -
                    transform.position.x;

                if (Mathf.Abs(direction) < 0.001f)
                {
                    direction =
                        spriteRenderer.flipX ? -1f : 1f;
                }

                enemyHealth.TakeDamage(
                    attackDamage,
                    Mathf.Sign(direction)
                );
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;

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