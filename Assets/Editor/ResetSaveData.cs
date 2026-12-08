using UnityEngine;
using UnityEditor;

public static class ResetSaveData
{
    [MenuItem("Paladin's Plight/Reset Save Data")]
    public static void ResetProgression()
    {
        bool confirmed = EditorUtility.DisplayDialog(
            "Reset Save Data",
            "Delete all Memory Fragments and permanent upgrades?",
            "Reset",
            "Cancel"
        );

        if (!confirmed)
            return;

        PlayerPrefs.DeleteKey(
            "PaladinsPlight.MemoryFragments"
        );

        PlayerPrefs.DeleteKey(
            "PaladinsPlight.Upgrade.AttackPower"
        );

        PlayerPrefs.DeleteKey(
            "PaladinsPlight.Upgrade.Health"
        );

        PlayerPrefs.DeleteKey(
            "PaladinsPlight.Upgrade.AttackSpeed"
        );

        PlayerPrefs.Save();

        Debug.Log("Paladin's Plight save data reset.");
    }
}