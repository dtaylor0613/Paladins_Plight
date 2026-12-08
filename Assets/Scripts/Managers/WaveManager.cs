using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    [Header("General Enemy Prefabs")]
    public GameObject enemyPrefab;
    public GameObject spearmanPrefab;

    [Header("Boss Prefabs")]
    public GameObject giantShadowCrawlerPrefab;
    public GameObject giantSpearmanPrefab;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Wave Settings")]
    public int startingEnemyCount = 2;
    public int enemiesAddedPerWave = 2;
    public float timeBetweenSpawns = 0.75f;
    public float timeBetweenWaves = 3f;

    [Header("Result Screen Settings")]
    public float endScreenDelay = 2f;

    [Header("References")]
    public PlayerHealth playerHealth;
    public PowerUpManager powerUpManager;
    public BossHealthUI bossHealthUI;

    [Header("Wave Information")]
    public int currentWave = 0;
    public int enemiesRemaining = 0;
    public bool waveInProgress = false;
    public bool runCompleted = false;

    [Header("Testing")]
    [Range(1, 20)]
    public int startingWaveForTesting = 1;

    private const int forestBossWave = 10;
    private const int finalBossWave = 20;

    private const string forestSceneName = "Game";
    private const string caveSceneName = "Cave";
    private const string defeatSceneName = "Defeat";
    private const string victorySceneName = "Victory";

    private List<EnemyHealth> activeEnemies =
        new List<EnemyHealth>();

    // Prevent enemies from being counted more than once
    private HashSet<EnemyHealth> recordedDeaths =
        new HashSet<EnemyHealth>();

    private int nextSpawnPoint = 0;
    private int enemiesWaitingToSpawn = 0;

    private PlayerMovement playerMovement;
    private PlayerCombat playerCombat;
    private PlayerPowerUps playerPowerUps;

    public event Action<string, bool> OnAnnouncement;

    // Stores player statistics between stages
    private class RunState
    {
        public float maxHealth;
        public float currentHealth;
        public float attackDamage;
        public float attackSpeedMultiplier;
        public float moveSpeed;
        public float dashCooldown;

        public int powerUpsCollected;
        public int nextWave;
    }

    private static RunState savedRunState;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetRunState()
    {
        savedRunState = null;
    }

    void Start()
    {
        // Automatically find the player
        if (playerHealth == null)
        {
            GameObject player =
                GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                playerHealth =
                    player.GetComponent<PlayerHealth>();
            }
        }

        // Verify references
        if (enemyPrefab == null ||
            spearmanPrefab == null ||
            giantShadowCrawlerPrefab == null ||
            giantSpearmanPrefab == null ||
            spawnPoints == null ||
            spawnPoints.Length == 0 ||
            playerHealth == null ||
            powerUpManager == null ||
            bossHealthUI == null)
        {
            Debug.LogError(
                "WaveManager is missing required references."
            );

            return;
        }

        // Get player components
        playerMovement =
            playerHealth.GetComponent<PlayerMovement>();

        playerCombat =
            playerHealth.GetComponent<PlayerCombat>();

        playerPowerUps =
            playerHealth.GetComponent<PlayerPowerUps>();

        if (playerMovement == null ||
            playerCombat == null ||
            playerPowerUps == null)
        {
            Debug.LogError(
                "Required player components are missing."
            );

            return;
        }

        // Verify spawn points
        foreach (Transform point in spawnPoints)
        {
            if (point == null)
            {
                Debug.LogError("A spawn point is missing.");
                return;
            }
        }

        // Verify enemy health components
        if (enemyPrefab.GetComponent<EnemyHealth>() == null ||
            spearmanPrefab.GetComponent<EnemyHealth>() == null ||
            giantShadowCrawlerPrefab
                .GetComponent<EnemyHealth>() == null ||
            giantSpearmanPrefab
                .GetComponent<EnemyHealth>() == null)
        {
            Debug.LogError(
                "An enemy prefab is missing EnemyHealth."
            );

            return;
        }

        enemiesRemaining = 0;
        waveInProgress = false;
        runCompleted = false;

        bossHealthUI.ClearBoss();

        string sceneName = gameObject.scene.name;

        // Determine the starting wave
        if (sceneName == caveSceneName)
        {
            if (savedRunState != null)
            {
                // Continue the existing run
                RestoreRunState();
            }
            else
            {
                // Start an independent cave test
                RunStatistics.BeginRun();

                currentWave = Mathf.Clamp(
                    startingWaveForTesting,
                    11,
                    finalBossWave
                ) - 1;
            }
        }
        else
        {
            // Start a completely new run
            savedRunState = null;

            RunStatistics.BeginRun();

            currentWave = Mathf.Clamp(
                startingWaveForTesting,
                1,
                finalBossWave
            ) - 1;
        }

        StartCoroutine(WaveLoop());
    }

    bool IsPlayerAlive()
    {
        return playerHealth != null &&
               !playerHealth.IsDead;
    }

    bool IsBossWave(int wave)
    {
        return wave == forestBossWave ||
               wave == finalBossWave;
    }

    IEnumerator WaveLoop()
    {
        Announce("GET READY");

        while (IsPlayerAlive() &&
               currentWave < finalBossWave)
        {
            // Preparation period
            yield return WaitWhileAlive(
                timeBetweenWaves
            );

            if (!IsPlayerAlive())
                break;

            currentWave++;
            waveInProgress = true;

            recordedDeaths.Clear();

            // Record the highest wave reached
            RunStatistics.RecordWaveStarted(currentWave);

            bool bossWave = IsBossWave(currentWave);

            List<GameObject> waveEnemies =
                BuildWave(currentWave);

            enemiesWaitingToSpawn = waveEnemies.Count;

            UpdateEnemyCount();

            if (bossWave)
            {
                Announce("BOSS WAVE " + currentWave);
            }
            else
            {
                Announce("WAVE " + currentWave);
            }

            Debug.Log(
                "Wave " + currentWave +
                " started with " +
                waveEnemies.Count + " enemies."
            );

            // Spawn enemies gradually
            for (int i = 0; i < waveEnemies.Count; i++)
            {
                if (!IsPlayerAlive())
                    break;

                SpawnEnemy(waveEnemies[i], bossWave);

                if (i < waveEnemies.Count - 1)
                {
                    yield return WaitWhileAlive(
                        timeBetweenSpawns
                    );
                }
            }

            // Wait until all enemies are destroyed
            while (IsPlayerAlive())
            {
                UpdateEnemyCount();

                if (enemiesRemaining == 0)
                    break;

                yield return null;
            }

            waveInProgress = false;

            // Update kills before ending the run
            UpdateEnemyCount();

            if (!IsPlayerAlive())
                break;

            bossHealthUI.ClearBoss();

            // Award wave completion fragments
            RunStatistics.RecordWaveCompleted();

            Debug.Log(
                "Wave " + currentWave + " completed!"
            );

            // Victory after defeating Wave 20
            if (currentWave == finalBossWave)
            {
                yield return EndRun(true);
                yield break;
            }

            if (bossWave)
            {
                Announce("BOSS DEFEATED");
            }
            else
            {
                Announce("WAVE COMPLETE");
            }

            // Verify the power-up manager
            if (powerUpManager == null ||
                !powerUpManager.isActiveAndEnabled)
            {
                Debug.LogError(
                    "PowerUpManager is unavailable."
                );

                yield break;
            }

            // Display power-up selection
            powerUpManager.ShowPowerUpSelection();

            if (!powerUpManager.IsSelecting)
            {
                Debug.LogError(
                    "Power-up selection failed to open."
                );

                yield break;
            }

            // Wait until a power-up is selected
            while (powerUpManager != null &&
                   powerUpManager.IsSelecting &&
                   IsPlayerAlive())
            {
                yield return null;
            }

            if (!IsPlayerAlive())
                break;

            if (powerUpManager == null ||
                !powerUpManager.isActiveAndEnabled)
            {
                Debug.LogError(
                    "PowerUpManager is unavailable."
                );

                yield break;
            }

            // Update the collected blessing count
            RunStatistics.RecordBlessings(
                playerPowerUps.powerUpsCollected
            );

            // Transition after the Wave 10 reward
            if (currentWave == forestBossWave &&
                gameObject.scene.name == forestSceneName)
            {
                TransitionToCave();

                yield break;
            }

            Debug.Log(
                "Power-up selected. Preparing next wave."
            );
        }

        // Player was defeated
        yield return EndRun(false);
    }

    void SaveRunState()
    {
        savedRunState = new RunState
        {
            maxHealth = playerHealth.maxHealth,

            currentHealth = playerHealth.currentHealth,

            attackDamage = playerCombat.attackDamage,

            attackSpeedMultiplier =
                playerCombat.attackSpeedMultiplier,

            moveSpeed = playerMovement.moveSpeed,

            dashCooldown = playerMovement.dashCooldown,

            powerUpsCollected =
                playerPowerUps.powerUpsCollected,

            nextWave = currentWave + 1
        };

        Debug.Log(
            "Run statistics saved." +
            "\nHealth: " + savedRunState.currentHealth +
            " / " + savedRunState.maxHealth +
            "\nAttack Damage: " +
            savedRunState.attackDamage +
            "\nAttack Speed: " +
            savedRunState.attackSpeedMultiplier +
            "\nMovement Speed: " +
            savedRunState.moveSpeed +
            "\nDash Cooldown: " +
            savedRunState.dashCooldown +
            "\nPower-Ups: " +
            savedRunState.powerUpsCollected +
            "\nNext Wave: " +
            savedRunState.nextWave
        );
    }

    void RestoreRunState()
    {
        if (savedRunState == null)
            return;

        // Restore health
        playerHealth.maxHealth =
            savedRunState.maxHealth;

        playerHealth.currentHealth =
            Mathf.Clamp(
                savedRunState.currentHealth,
                0f,
                playerHealth.maxHealth
            );

        // Restore combat upgrades
        playerCombat.attackDamage =
            savedRunState.attackDamage;

        playerCombat.attackSpeedMultiplier =
            savedRunState.attackSpeedMultiplier;

        // Restore movement upgrades
        playerMovement.moveSpeed =
            savedRunState.moveSpeed;

        playerMovement.dashCooldown =
            savedRunState.dashCooldown;

        // Restore blessing count
        playerPowerUps.powerUpsCollected =
            savedRunState.powerUpsCollected;

        currentWave = savedRunState.nextWave - 1;

        Debug.Log(
            "Run statistics restored. Preparing Wave " +
            savedRunState.nextWave
        );

        savedRunState = null;
    }

    void TransitionToCave()
    {
        if (!Application.CanStreamedLevelBeLoaded(
                caveSceneName))
        {
            Debug.LogError(
                "The Cave scene is missing from Build Settings."
            );

            return;
        }

        SaveRunState();

        Debug.Log("Loading Cave scene...");

        SceneManager.LoadScene(
            caveSceneName,
            LoadSceneMode.Single
        );
    }

    List<GameObject> BuildWave(int wave)
    {
        List<GameObject> waveEnemies =
            new List<GameObject>();

        // Forest boss
        if (wave == forestBossWave)
        {
            waveEnemies.Add(giantShadowCrawlerPrefab);
            return waveEnemies;
        }

        // Cave boss
        if (wave == finalBossWave)
        {
            waveEnemies.Add(giantSpearmanPrefab);
            return waveEnemies;
        }

        // Calculate the number of enemies
        int enemyCount = Mathf.Max(
            1,
            startingEnemyCount +
            ((wave - 1) * enemiesAddedPerWave)
        );

        // Determine enemy distribution
        float spearmanPercentage = 0f;

        if (wave >= 16)
        {
            spearmanPercentage = 0.60f;
        }
        else if (wave >= 11)
        {
            spearmanPercentage = 0.50f;
        }
        else if (wave >= 6)
        {
            spearmanPercentage = 0.40f;
        }
        else if (wave >= 3)
        {
            spearmanPercentage = 0.25f;
        }

        int spearmanCount = Mathf.RoundToInt(
            enemyCount * spearmanPercentage
        );

        if (wave >= 3 && enemyCount >= 2)
        {
            spearmanCount = Mathf.Clamp(
                spearmanCount,
                1,
                enemyCount - 1
            );
        }

        int shadowCrawlerCount =
            enemyCount - spearmanCount;

        // Add ShadowCrawlers
        for (int i = 0; i < shadowCrawlerCount; i++)
        {
            waveEnemies.Add(enemyPrefab);
        }

        // Add Spearmen
        for (int i = 0; i < spearmanCount; i++)
        {
            waveEnemies.Add(spearmanPrefab);
        }

        ShuffleEnemies(waveEnemies);

        return waveEnemies;
    }

    void ShuffleEnemies(List<GameObject> enemies)
    {
        for (int i = enemies.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(
                0,
                i + 1
            );

            GameObject temporaryEnemy = enemies[i];

            enemies[i] = enemies[randomIndex];

            enemies[randomIndex] = temporaryEnemy;
        }
    }

    IEnumerator WaitWhileAlive(float duration)
    {
        float endTime = Time.time + duration;

        while (Time.time < endTime && IsPlayerAlive())
        {
            yield return null;
        }
    }

    void SpawnEnemy(GameObject prefab, bool bossWave)
    {
        Transform spawnPoint;

        if (bossWave)
        {
            spawnPoint = GetFarthestSpawnPoint();
        }
        else
        {
            spawnPoint = spawnPoints[nextSpawnPoint];

            nextSpawnPoint =
                (nextSpawnPoint + 1) % spawnPoints.Length;
        }

        // Create the enemy
        GameObject enemy = Instantiate(
            prefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        EnemyHealth enemyHealth =
            enemy.GetComponent<EnemyHealth>();

        activeEnemies.Add(enemyHealth);

        enemiesWaitingToSpawn--;

        // Configure the boss health bar
        if (bossWave)
        {
            string bossName;

            if (currentWave == forestBossWave)
            {
                bossName = "Giant ShadowCrawler";
            }
            else
            {
                bossName = "Giant Spearman";
            }

            bossHealthUI.SetBoss(
                enemyHealth,
                bossName
            );
        }

        UpdateEnemyCount();
    }

    Transform GetFarthestSpawnPoint()
    {
        Transform farthestPoint = spawnPoints[0];

        float greatestDistance = -1f;

        foreach (Transform point in spawnPoints)
        {
            float distance = Mathf.Abs(
                point.position.x -
                playerHealth.transform.position.x
            );

            if (distance > greatestDistance)
            {
                greatestDistance = distance;
                farthestPoint = point;
            }
        }

        return farthestPoint;
    }

    IEnumerator EndRun(bool victory)
    {
        waveInProgress = false;
        runCompleted = victory;
        enemiesWaitingToSpawn = 0;

        // Record any remaining enemy deaths
        UpdateEnemyCount();

        savedRunState = null;

        bossHealthUI.ClearBoss();

        // Record final blessing count
        RunStatistics.RecordBlessings(
            playerPowerUps.powerUpsCollected
        );

        // Finalize statistics and save currency
        RunStatistics.FinishRun(victory);

        // Disable player movement
        if (playerMovement != null)
        {
            playerMovement.CancelDash();
            playerMovement.enabled = false;
        }

        // Disable player combat
        if (playerCombat != null)
        {
            playerCombat.CancelAttack();
            playerCombat.enabled = false;
        }

        Rigidbody2D playerRb =
            playerHealth.GetComponent<Rigidbody2D>();

        if (playerRb != null)
        {
            playerRb.velocity = Vector2.zero;
        }

        Animator playerAnimator =
            playerHealth.GetComponentInChildren<Animator>();

        if (playerAnimator != null)
        {
            playerAnimator.SetFloat("Speed", 0f);
        }

        string resultScene;

        if (victory)
        {
            enemiesRemaining = 0;

            Announce("RUN COMPLETE", true);

            resultScene = victorySceneName;
        }
        else
        {
            Announce("YOU DIED", true);

            resultScene = defeatSceneName;
        }

        // Allow time for the final announcement
        // and the player's death animation
        yield return new WaitForSecondsRealtime(
            endScreenDelay
        );

        // Verify that the result scene exists
        if (!Application.CanStreamedLevelBeLoaded(
                resultScene))
        {
            Debug.LogError(
                resultScene +
                " is missing from Build Settings."
            );

            yield break;
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            resultScene,
            LoadSceneMode.Single
        );
    }

    void Update()
    {
        UpdateEnemyCount();
    }

    void UpdateEnemyCount()
    {
        // Check every tracked enemy
        for (int i = activeEnemies.Count - 1;
             i >= 0;
             i--)
        {
            EnemyHealth enemy = activeEnemies[i];

            // Remove destroyed enemies
            if (enemy == null)
            {
                activeEnemies.RemoveAt(i);
                continue;
            }

            // Record the kill only once
            if (enemy.IsDead &&
                recordedDeaths.Add(enemy))
            {
                RunStatistics.RecordEnemyDefeated(
                    currentWave
                );
            }
        }

        enemiesRemaining =
            activeEnemies.Count + enemiesWaitingToSpawn;
    }

    void Announce(
        string message,
        bool permanent = false
    )
    {
        OnAnnouncement?.Invoke(message, permanent);
    }

    void OnDrawGizmosSelected()
    {
        if (spawnPoints == null)
            return;

        Gizmos.color = Color.magenta;

        foreach (Transform spawnPoint in spawnPoints)
        {
            if (spawnPoint == null)
                continue;

            Gizmos.DrawWireSphere(
                spawnPoint.position,
                0.4f
            );

            Gizmos.DrawLine(
                spawnPoint.position,
                spawnPoint.position + Vector3.up
            );
        }
    }
}