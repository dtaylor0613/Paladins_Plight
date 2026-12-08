using UnityEngine;

[DefaultExecutionOrder(-10)]
public class EnemyMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2.5f;
    public float detectionRange = 8f;
    public float attackRange = 1.2f;

    [Header("Sprite Settings")]
    public bool spriteFacesLeft = true;

    [Header("References")]
    public Transform player;
    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public bool IsInAttackRange { get; private set; }
    public bool IsPlayerDetected { get; private set; }
    public bool IsMovementLocked { get; private set; }

    private float horizontalMovement;

    private float knockbackVelocity;
    private float knockbackEndTime;

    private float nextPlayerSearchTime;

    public bool IsKnockedBack
    {
        get { return Time.time < knockbackEndTime; }
    }

    public float FacingDirection
    {
        get
        {
            SpriteRenderer sr = spriteRenderer;

            if (sr == null)
                sr = GetComponentInChildren<SpriteRenderer>();

            bool flipped = sr != null && sr.flipX;

            if (spriteFacesLeft)
                return flipped ? 1f : -1f;

            return flipped ? -1f : 1f;
        }
    }

    void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Automatically locate the player
        FindPlayer();
    }

    void FindPlayer()
    {
        // Preserve an existing player reference
        if (player != null)
            return;

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        // Search for the player if no reference exists
        if (player == null)
        {
            if (Time.time >= nextPlayerSearchTime)
            {
                FindPlayer();

                nextPlayerSearchTime = Time.time + 1f;
            }
        }

        // Remain idle if the player cannot be found
        if (player == null)
        {
            horizontalMovement = 0f;

            IsPlayerDetected = false;
            IsInAttackRange = false;

            animator.SetFloat("Speed", 0f);

            return;
        }

        // Calculate direction and distance
        Vector2 direction =
            player.position - transform.position;

        float distance = direction.magnitude;

        float horizontalDistance =
            Mathf.Abs(direction.x);

        IsPlayerDetected = distance <= detectionRange;

        IsInAttackRange = distance <= attackRange;

        horizontalMovement = 0f;

        // Prevent normal movement during attacks,
        // hit reactions, and knockback
        if (IsMovementLocked || IsKnockedBack)
        {
            animator.SetFloat("Speed", 0f);
            return;
        }

        if (IsPlayerDetected)
        {
            // Face the player
            if (horizontalDistance > 0.05f)
            {
                FacePlayer(direction.x);
            }

            // Chase the player
            if (horizontalDistance > attackRange)
            {
                horizontalMovement =
                    Mathf.Sign(direction.x) * moveSpeed;
            }
        }

        animator.SetFloat(
            "Speed",
            Mathf.Abs(horizontalMovement)
        );
    }

    void FixedUpdate()
    {
        // Knockback takes priority over normal movement
        if (IsKnockedBack)
        {
            rb.velocity = new Vector2(
                knockbackVelocity,
                rb.velocity.y
            );
        }
        else if (IsMovementLocked)
        {
            rb.velocity = new Vector2(
                0f,
                rb.velocity.y
            );
        }
        else
        {
            rb.velocity = new Vector2(
                horizontalMovement,
                rb.velocity.y
            );
        }
    }

    void FacePlayer(float direction)
    {
        if (spriteFacesLeft)
        {
            spriteRenderer.flipX = direction > 0f;
        }
        else
        {
            spriteRenderer.flipX = direction < 0f;
        }
    }

    public void SetMovementLocked(bool locked)
    {
        IsMovementLocked = locked;

        if (locked)
        {
            horizontalMovement = 0f;

            rb.velocity = new Vector2(
                0f,
                rb.velocity.y
            );

            animator.SetFloat("Speed", 0f);
        }
    }

    public void ApplyKnockback(
        float direction,
        float speed,
        float duration)
    {
        if (speed <= 0f ||
            duration <= 0f ||
            Mathf.Abs(direction) < 0.001f)
        {
            return;
        }

        knockbackVelocity =
            Mathf.Sign(direction) * speed;

        knockbackEndTime =
            Time.time + duration;

        horizontalMovement = 0f;

        rb.velocity = new Vector2(
            knockbackVelocity,
            rb.velocity.y
        );
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}