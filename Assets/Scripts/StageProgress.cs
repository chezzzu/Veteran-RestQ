using UnityEngine;

public static class StageProgress
{
    public static int UnlockedStage
    {
        get
        {
            return PlayerPrefs.GetInt("UnlockedStage", 1);
        }
    }

    public static void UnlockNextStage(int completedStage)
    {
        int nextStage = completedStage + 1;

        if (nextStage > UnlockedStage && nextStage <= 3)
        {
            PlayerPrefs.SetInt("UnlockedStage", nextStage);
            PlayerPrefs.Save();
        }
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey("UnlockedStage");
        PlayerPrefs.Save();

        Debug.Log("Progress berhasil direset. Stage 1 terbuka.");
    }
    public static void UnlockAllStages()
    {
        PlayerPrefs.SetInt("UnlockedStage", 3);
        PlayerPrefs.Save();

        Debug.Log("Testing: Semua stage berhasil dibuka!");
    }
}