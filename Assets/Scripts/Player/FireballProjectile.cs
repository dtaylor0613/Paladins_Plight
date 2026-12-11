using UnityEngine;

public class FireballProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float moveSpeed = 8f;
    public float lifetime = 3f;
    public float hitRadius = 0.2f;

    private Vector2 direction;
    private float damage;
    private LayerMask enemyLayer;

    private float remainingLifetime;
    private bool initialized;
    private bool finished;

    public void Initialize(
        Vector2 fireDirection,
        float fireDamage,
        LayerMask targetLayer)
    {
        direction = fireDirection.normalized;
        damage = fireDamage;
        enemyLayer = targetLayer;

        remainingLifetime = lifetime;
        initialized = true;

        // Face the direction of movement
        SpriteRenderer spriteRenderer =
            GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction.x < 0f;
        }
    }

    void FixedUpdate()
    {
        if (!initialized || finished)
            return;

        // Remove projectiles when the run ends
        if (RunStatistics.RunFinished)
        {
            DestroyProjectile();
            return;
        }

        remainingLifetime -= Time.fixedDeltaTime;

        if (remainingLifetime <= 0f)
        {
            DestroyProjectile();
            return;
        }

        Vector2 startPosition = transform.position;

        float moveDistance =
            moveSpeed * Time.fixedDeltaTime;

        // Check enemies already touching the projectile
        Collider2D[] overlappingEnemies =
            Physics2D.OverlapCircleAll(
                startPosition,
                hitRadius,
                enemyLayer
            );

        foreach (Collider2D enemyCollider
                 in overlappingEnemies)
        {
            if (TryDamageEnemy(enemyCollider))
                return;
        }

        // Check for enemies along the movement path
        RaycastHit2D[] hits = Physics2D.CircleCastAll(
            startPosition,
            hitRadius,
            direction,
            moveDistance,
            enemyLayer
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (TryDamageEnemy(hit.collider))
                return;
        }

        // Move the fireball
        transform.position +=
            (Vector3)(direction * moveDistance);
    }

    bool TryDamageEnemy(Collider2D enemyCollider)
    {
        if (enemyCollider == null)
            return false;

        EnemyHealth enemyHealth =
            enemyCollider.GetComponentInParent<EnemyHealth>();

        if (enemyHealth == null || enemyHealth.IsDead)
            return false;

        // Apply damage using the existing health system
        enemyHealth.TakeDamage(
            damage,
            direction.x > 0f ? 1 : -1
        );

        // Fireballs disappear after hitting an enemy
        DestroyProjectile();

        return true;
    }

    void DestroyProjectile()
    {
        finished = true;
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            hitRadius
        );
    }
}