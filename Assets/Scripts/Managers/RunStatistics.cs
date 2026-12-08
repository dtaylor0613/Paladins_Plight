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

    // Memory Fragment rewards
    private const int enemyReward = 1;
    private const int waveReward = 5;
    private const int forestBossReward = 25;
    private const int caveBossReward = 50;
    private const int victoryReward = 100;

    // Reset statistics when entering Play Mode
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