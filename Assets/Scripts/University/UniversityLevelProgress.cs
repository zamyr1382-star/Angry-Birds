using UnityEngine;

/// <summary>
/// ذخیره ستاره‌ها و بازکردن مرحله بعد برای بازی ۸ مرحله‌ای.
/// مستقل از GameManager پایه است تا منطق تیرکمان دست‌نخورده بماند.
/// </summary>
public static class UniversityLevelProgress
{
    public const int LevelCount = 8;
    private const string UnlockedKey = "USC_UnlockedLevel";
    private const string StarsPrefix = "USC_LevelStars_";

    public static int HighestUnlockedLevel
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedKey, 1), 1, LevelCount); }
    }

    public static bool IsUnlocked(int level)
    {
        return level >= 1 && level <= HighestUnlockedLevel;
    }

    public static int GetStars(int level)
    {
        if (level < 1 || level > LevelCount) return 0;
        return Mathf.Clamp(PlayerPrefs.GetInt(StarsPrefix + level, 0), 0, 3);
    }

    public static void CompleteLevel(int level, int stars)
    {
        if (level < 1 || level > LevelCount) return;

        stars = Mathf.Clamp(stars, 0, 3);
        string key = StarsPrefix + level;
        if (stars > PlayerPrefs.GetInt(key, 0))
            PlayerPrefs.SetInt(key, stars);

        int nextLevel = Mathf.Min(level + 1, LevelCount);
        if (nextLevel > HighestUnlockedLevel)
            PlayerPrefs.SetInt(UnlockedKey, nextLevel);

        PlayerPrefs.Save();
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
        for (int i = 1; i <= LevelCount; i++)
            PlayerPrefs.DeleteKey(StarsPrefix + i);
        PlayerPrefs.Save();
    }
}
