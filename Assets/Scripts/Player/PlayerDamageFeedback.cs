using UnityEngine;

public class PlayerDamageFeedback : MonoBehaviour
{
    [Header("Flash Settings")]
    public float flashInterval = 0.08f;

    [Range(0f, 1f)]
    public float flashAlpha = 0.25f;

    public bool flashWhileDashing = false;

    [Header("References")]
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public SpriteRenderer spriteRenderer;

    private Color originalColor;

    void Awake()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        originalColor = spriteRenderer.color;
    }

    void LateUpdate()
    {
        // Restore normal appearance after death
        if (playerHealth.IsDead)
        {
            spriteRenderer.color = originalColor;
            return;
        }

        // Determine whether the player should flash
        bool shouldFlash = playerHealth.IsInvincible;

        // Do not flash while dashing unless enabled
        if (playerMovement.IsDashing && !flashWhileDashing)
        {
            shouldFlash = false;
        }

        if (shouldFlash)
        {
            float interval = Mathf.Max(0.01f, flashInterval);

            bool isFlashing =
                Mathf.FloorToInt(Time.time / interval) % 2 == 0;

            Color flashColor = originalColor;

            flashColor.a = isFlashing
                ? originalColor.a * flashAlpha
                : originalColor.a;

            spriteRenderer.color = flashColor;
        }
        else
        {
            // Restore the original sprite appearance
            spriteRenderer.color = originalColor;
        }
    }

    void OnDisable()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
}