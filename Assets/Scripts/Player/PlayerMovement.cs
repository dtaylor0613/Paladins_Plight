using UnityEngine;

[DefaultExecutionOrder(-20)]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Range(0f, 1f)]
    public float jumpCutMultiplier = 0.5f;

    [Header("Dash Settings")]
    public KeyCode dashKey = KeyCode.LeftShift;
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;
    public bool allowAirDash = true;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("References")]
    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public PlayerCombat playerCombat;
    public PlayerHealth playerHealth;

    private float horizontalInput;
    private bool isGrounded;
    private bool jumpInProgress;

    private bool isDashing;
    private float dashEndTime;
    private float nextDashTime;
    private float dashDirection;

    public bool IsGrounded
    {
        get
        {
            return isGrounded && !jumpInProgress;
        }
    }

    public bool IsDashing
    {
        get { return isDashing; }
    }

    void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (playerCombat == null)
            playerCombat = GetComponent<PlayerCombat>();

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (playerHealth != null && playerHealth.IsDead)
            return;

        // Horizontal movement input
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Check whether the player is touching the ground
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Allow ground detection again when the player
        // is no longer moving upward from a jump
        if (jumpInProgress && rb.velocity.y <= 0f)
        {
            jumpInProgress = false;
        }

        // End dash
        if (isDashing && Time.time >= dashEndTime)
        {
            CancelDash();
        }

        // Check combat and damage states
        bool isAttacking = playerCombat != null &&
                           playerCombat.IsAttacking;

        bool isHurt = playerHealth != null &&
                      playerHealth.IsHurt;

        // Allow normal movement controls
        if (!isDashing && !isAttacking && !isHurt)
        {
            // Change facing direction
            if (horizontalInput > 0)
                spriteRenderer.flipX = false;
            else if (horizontalInput < 0)
                spriteRenderer.flipX = true;

            // Ground and air dashing
            if (Input.GetKeyDown(dashKey) &&
                (IsGrounded || allowAirDash) &&
                Time.time >= nextDashTime)
            {
                StartDash();
            }
            else
            {
                // Jump
                if ((Input.GetKeyDown(KeyCode.W) ||
                     Input.GetKeyDown(KeyCode.UpArrow)) &&
                     IsGrounded)
                {
                    Jump();
                }

                // Variable jump height
                if ((Input.GetKeyUp(KeyCode.W) ||
                     Input.GetKeyUp(KeyCode.UpArrow)) &&
                     !Input.GetKey(KeyCode.W) &&
                     !Input.GetKey(KeyCode.UpArrow) &&
                     rb.velocity.y > 0f)
                {
                    rb.velocity = new Vector2(
                        rb.velocity.x,
                        rb.velocity.y * jumpCutMultiplier
                    );
                }
            }
        }

        // Update animations
        animator.SetFloat(
            "Speed",
            isHurt ? 0f : Mathf.Abs(horizontalInput)
        );

        animator.SetBool("IsGrounded", IsGrounded);
        animator.SetFloat("VerticalVelocity", rb.velocity.y);
        animator.SetBool("IsDashing", isDashing);
    }

    void FixedUpdate()
    {
        if (playerHealth != null && playerHealth.IsDead)
            return;

        bool isAttacking = playerCombat != null &&
                           playerCombat.IsAttacking;

        bool isHurt = playerHealth != null &&
                      playerHealth.IsHurt;

        // Knockback takes priority
        if (isHurt)
        {
            rb.velocity = new Vector2(
                playerHealth.KnockbackVelocity,
                rb.velocity.y
            );
        }
        else if (isDashing)
        {
            // Ground and air dash movement
            rb.velocity = new Vector2(
                dashDirection * dashSpeed,
                rb.velocity.y
            );
        }
        else if (isAttacking)
        {
            // Disable horizontal movement while attacking
            rb.velocity = new Vector2(
                0f,
                rb.velocity.y
            );
        }
        else
        {
            // Normal horizontal movement
            rb.velocity = new Vector2(
                horizontalInput * moveSpeed,
                rb.velocity.y
            );
        }
    }

    void Jump()
    {
        // Explicitly mark the player as jumping
        jumpInProgress = true;
        isGrounded = false;

        rb.velocity = new Vector2(
            rb.velocity.x,
            jumpForce
        );
    }

    void StartDash()
    {
        isDashing = true;

        dashDirection =
            spriteRenderer.flipX ? -1f : 1f;

        dashEndTime =
            Time.time + dashDuration;

        nextDashTime =
            dashEndTime + dashCooldown;
    }

    public void CancelDash()
    {
        isDashing = false;

        if (animator != null)
        {
            animator.SetBool("IsDashing", false);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }
    }
}