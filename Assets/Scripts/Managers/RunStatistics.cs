using UnityEngine;

public static class RunStatistics
{
    public static int WaveReached { get; private set; }
    public static int EnemiesDefeated { get; private set; }
    public static int WavesCompleted { get; private set; }
    public static int BlessingsCollected { get; private set; }
    public static int MemoryFragmentsEarned { get; private set; }

    public static bool WasVictorious { get; private set; }
    public static bool RunFinished { get; private set; }

    // Fireball blessing statistics
    public static int FireballLevel { get; private set; }
    public static float FireballDamage { get; private set; }

    // Starting fireball damage
    private const float initialFireballDamage = 20f;

    // Memory Fragment rewards
    private const int enemyReward = 1;
    private const int waveReward = 5;
    private const int forestBossReward = 25;
    private const int caveBossReward = 50;
    private const int victoryReward = 100;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void BeginRun()
    {
        WaveReached = 0;
        EnemiesDefeated = 0;
        WavesCompleted = 0;
        BlessingsCollected = 0;
        MemoryFragmentsEarned = 0;

        WasVictorious = false;
        RunFinished = false;

        // Reset fireball upgrades for a new run
        FireballLevel = 0;
        FireballDamage = 0f;
    }

    public static void RecordWaveStarted(int wave)
    {
        if (RunFinished)
            return;

        WaveReached = Mathf.Max(WaveReached, wave);
    }

    public static void RecordEnemyDefeated(int wave)
    {
        if (RunFinished)
            return;

        EnemiesDefeated++;

        if (wave == 10)
        {
            MemoryFragmentsEarned += forestBossReward;
        }
        else if (wave == 20)
        {
            MemoryFragmentsEarned += caveBossReward;
        }
        else
        {
            MemoryFragmentsEarned += enemyReward;
        }
    }

    public static void RecordWaveCompleted()
    {
        if (RunFinished)
            return;

        WavesCompleted++;
        MemoryFragmentsEarned += waveReward;
    }

    public static void RecordBlessings(int amount)
    {
        if (RunFinished)
            return;

        BlessingsCollected = amount;
    }

    // Unlock or upgrade automatic fireballs
    public static void RecordFireballBlessing(
        float damageIncrease)
    {
        if (RunFinished)
            return;

        FireballLevel++;

        // First selection unlocks fireballs
        if (FireballLevel == 1)
        {
            FireballDamage = initialFireballDamage;
        }
        else
        {
            // Additional selections increase damage
            FireballDamage +=
                Mathf.Max(0f, damageIncrease);
        }

        Debug.Log(
            "Divine Flame Level: " + FireballLevel +
            "\nFireball Damage: " + FireballDamage
        );
    }

    public static void FinishRun(bool victory)
    {
        // Prevent duplicate rewards
        if (RunFinished)
            return;

        WasVictorious = victory;
        RunFinished = true;

        if (victory)
        {
            MemoryFragmentsEarned += victoryReward;
        }

        // Permanently save earned currency
        PlayerProgression.AddMemoryFragments(
            MemoryFragmentsEarned
        );

        Debug.Log(
            "Run Finished" +
            "\nVictory: " + WasVictorious +
            "\nWave Reached: " + WaveReached +
            "\nEnemies Defeated: " + EnemiesDefeated +
            "\nWaves Completed: " + WavesCompleted +
            "\nBlessings Collected: " + BlessingsCollected +
            "\nMemory Fragments Earned: " +
            MemoryFragmentsEarned
        );
    }
}