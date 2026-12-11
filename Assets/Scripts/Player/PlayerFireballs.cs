using UnityEngine;

public class PlayerFireballs : MonoBehaviour
{
    [Header("Fireball Settings")]
    public FireballProjectile fireballPrefab;
    public float fireInterval = 3f;

    [Header("Spawn Settings")]
    public float spawnHeight = 0.65f;
    public float horizontalOffset = 0.35f;

    [Header("References")]
    public PlayerHealth playerHealth;
    public LayerMask enemyLayer;

    [Header("Current Fireball Stats")]
    public float fireballDamage;
    public bool fireballsUnlocked;

    private float fireTimer;

    void Awake()
    {
        if (playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealth>();
        }

        fireTimer = fireInterval;
    }

    void Update()
    {
        // Retrieve the current damage for this run
        fireballDamage = RunStatistics.FireballDamage;

        fireballsUnlocked = fireballDamage > 0f;

        // Do not fire before unlocking the blessing
        if (!fireballsUnlocked)
        {
            fireTimer = fireInterval;
            return;
        }

        // Stop firing when the player dies
        if (playerHealth == null ||
            playerHealth.IsDead ||
            RunStatistics.RunFinished)
        {
            return;
        }

        // Pause while selecting blessings
        if (Time.timeScale == 0f)
            return;

        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            FireInBothDirections();

            fireTimer = Mathf.Max(0.01f, fireInterval);
        }
    }

    void FireInBothDirections()
    {
        if (fireballPrefab == null)
        {
            Debug.LogWarning(
                "Fireball prefab has not been assigned."
            );

            return;
        }

        SpawnFireball(Vector2.left);
        SpawnFireball(Vector2.right);
    }

    void SpawnFireball(Vector2 direction)
    {
        Vector3 spawnPosition =
            transform.position +
            new Vector3(
                direction.x * horizontalOffset,
                spawnHeight,
                0f
            );

        FireballProjectile fireball = Instantiate(
            fireballPrefab,
            spawnPosition,
            Quaternion.identity
        );

        fireball.Initialize(
            direction,
            fireballDamage,
            enemyLayer
        );
    }
}