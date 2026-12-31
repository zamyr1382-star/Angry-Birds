using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// انتخاب مرحله جدید؛ هشت کارت با قفل، نام مرحله و امتیاز ستاره‌ای.
/// </summary>
public sealed class UniversityLevelSelectUI : MonoBehaviour
{
    private readonly string[] stageNames =
    {
        "آغاز ماجرا",
        "برج چوبی",
        "پل سنگی",
        "دو برج",
        "هرم دفاعی",
        "دژ مستحکم",
        "قلعه چندطبقه",
        "چالش نهایی"
    };

    private readonly Color unlockedColor = new Color(0.13f, 0.37f, 0.40f, 0.96f);
    private readonly Color lockedColor = new Color(0.24f, 0.29f, 0.32f, 0.93f);

    private void Start()
    {
        SyncLegacyProgress();
        Build();
    }

    private void SyncLegacyProgress()
    {
        for (int i = 1; i <= UniversityLevelProgress.LevelCount; i++)
        {
            int legacyStars = Mathf.Clamp(PlayerPrefs.GetInt("level" + i, 0), 0, 3);
            if (legacyStars > 0)
                UniversityLevelProgress.CompleteLevel(i, legacyStars);
        }
    }

    private void Build()
    {
        Canvas canvas = UniversityUIFactory.CreateCanvas("USC Level Select Canvas");
        Transform root = canvas.transform;

        UniversityUIFactory.AddImage(root, "Sky", Vector2.zero, new Vector2(1600, 900),
            new Color(0.37f, 0.66f, 0.78f, 1f));
        UniversityUIFactory.AddImage(root, "Hill", new Vector2(0, -280), new Vector2(1700, 270),
            new Color(0.28f, 0.53f, 0.43f, 1f));
        UniversityUIFactory.AddImage(root, "Ground", new Vector2(0, -430), new Vector2(1700, 100),
            new Color(0.31f, 0.27f, 0.20f, 1f));

        UniversityUIFactory.AddImage(root, "Header", new Vector2(0, 365), new Vector2(1050, 100),
            new Color(0.07f, 0.17f, 0.25f, 0.88f));
        UniversityUIFactory.AddText(root, "Header Title", new Vector2(0, 365), new Vector2(1000, 85),
            "انتخاب مرحله", 58, Color.white);
        UniversityUIFactory.AddText(root, "Header Subtitle", new Vector2(0, 297), new Vector2(1000, 48),
            "با تکمیل هر مرحله، مسیر مرحله بعد باز می‌شود", 25, new Color(1f, 0.88f, 0.60f, 1f));

        int highest = UniversityLevelProgress.HighestUnlockedLevel;
        int[] stars = new int[UniversityLevelProgress.LevelCount];

        for (int i = 1; i <= UniversityLevelProgress.LevelCount; i++)
            stars[i - 1] = UniversityLevelProgress.GetStars(i);

        float[] columns = { -555f, -185f, 185f, 555f };
        float[] rows = { 105f, -150f };

        for (int i = 1; i <= UniversityLevelProgress.LevelCount; i++)
        {
            int level = i;
            bool unlocked = level <= highest;
            int row = (i - 1) / 4;
            int column = (i - 1) % 4;
            Vector2 position = new Vector2(columns[column], rows[row]);

            Button card = UniversityUIFactory.AddButton(root, "Level Card " + level,
                position, new Vector2(320, 220), "", unlocked ? unlockedColor : lockedColor,
                unlocked ? (System.Action)delegate { StartLevel(level); } : null);
            card.interactable = unlocked;

            UniversityUIFactory.AddText(card.transform, "Level Number",
                new Vector2(0, 63), new Vector2(280, 58), level.ToString(), 48,
                unlocked ? new Color(1f, 0.84f, 0.38f, 1f) : new Color(0.65f, 0.69f, 0.71f, 1f), false);

            UniversityUIFactory.AddText(card.transform, "Level Name",
                new Vector2(0, 5), new Vector2(290, 48), stageNames[level - 1], 25,
                Color.white);

            string rating = unlocked ? BuildStars(stars[level - 1]) : "قفل";
            UniversityUIFactory.AddText(card.transform, "Stars",
                new Vector2(0, -63), new Vector2(280, 45), rating, 25,
                unlocked ? new Color(1f, 0.82f, 0.25f, 1f) : new Color(0.82f, 0.86f, 0.88f, 1f));
        }

        UniversityUIFactory.AddButton(root, "Back Button", new Vector2(0, -390),
            new Vector2(300, 62), "بازگشت به منوی اصلی",
            new Color(0.12f, 0.31f, 0.36f, 1f), BackToMainMenu);
    }

    private string BuildStars(int count)
    {
        if (count <= 0) return "بدون ستاره";
        string value = "";
        for (int i = 0; i < count; i++) value += "★ ";
        return value.Trim();
    }

    private void StartLevel(int level)
    {
        if (!UniversityLevelProgress.IsUnlocked(level)) return;

        PlayerPrefs.SetString("nowLevel", "level" + level);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Game");
    }

    private void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
