using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// منوی اصلی فارسی با هویت بصری اختصاصی نسخه دانشگاه علم و فرهنگ.
/// </summary>
public sealed class UniversityMainMenuUI : MonoBehaviour
{
    public Sprite redBirdSprite;
    public Sprite pigSprite;

    private void Start()
    {
        Build();
    }

    private void Build()
    {
        Canvas canvas = UniversityUIFactory.CreateCanvas("USC Main Menu Canvas");
        Transform root = canvas.transform;

        UniversityUIFactory.AddImage(root, "Sky", Vector2.zero, new Vector2(1600, 900),
            new Color(0.42f, 0.72f, 0.84f, 1f));
        UniversityUIFactory.AddImage(root, "Distant Hill", new Vector2(0, -235), new Vector2(1750, 260),
            new Color(0.31f, 0.57f, 0.58f, 1f));
        UniversityUIFactory.AddImage(root, "Grass", new Vector2(0, -390), new Vector2(1700, 170),
            new Color(0.25f, 0.48f, 0.31f, 1f));
        UniversityUIFactory.AddImage(root, "Ground", new Vector2(0, -455), new Vector2(1700, 75),
            new Color(0.33f, 0.29f, 0.22f, 1f));

        UniversityUIFactory.AddImage(root, "Title Panel", new Vector2(0, 218), new Vector2(900, 205),
            new Color(0.07f, 0.17f, 0.25f, 0.88f));

        UniversityUIFactory.AddText(root, "Game Title", new Vector2(0, 265), new Vector2(850, 100),
            "پرندگان خشمگین", 76, Color.white);
        UniversityUIFactory.AddText(root, "University Subtitle", new Vector2(0, 195), new Vector2(850, 60),
            "نسخه ویژه دانشگاه علم و فرهنگ", 30, new Color(1f, 0.82f, 0.38f, 1f));

        if (redBirdSprite != null)
            UniversityUIFactory.AddImage(root, "Red Bird Artwork", new Vector2(-515, 15),
                new Vector2(280, 280), Color.white, redBirdSprite);

        if (pigSprite != null)
            UniversityUIFactory.AddImage(root, "Pig Artwork", new Vector2(515, 12),
                new Vector2(260, 260), Color.white, pigSprite);

        UniversityUIFactory.AddImage(root, "Wooden Accent", new Vector2(0, 67),
            new Vector2(430, 18), new Color(0.55f, 0.31f, 0.14f, 1f));

        UniversityUIFactory.AddButton(root, "Continue Button", new Vector2(0, -72),
            new Vector2(420, 78), "ادامه بازی", new Color(0.14f, 0.43f, 0.46f, 1f), ContinueGame);

        UniversityUIFactory.AddButton(root, "Level Select Button", new Vector2(0, -170),
            new Vector2(420, 78), "انتخاب مرحله", new Color(0.82f, 0.48f, 0.16f, 1f), OpenLevelSelect);

        UniversityUIFactory.AddButton(root, "Exit Button", new Vector2(0, -268),
            new Vector2(420, 70), "خروج از بازی", new Color(0.28f, 0.32f, 0.36f, 1f), ExitGame);

        UniversityUIFactory.AddText(root, "Footer", new Vector2(0, -420), new Vector2(1000, 40),
            "پروژه آموزشی بازی‌سازی • هشت مرحله قابل‌بازی", 20, new Color(1f, 1f, 1f, 0.92f));
    }

    private void ContinueGame()
    {
        int level = UniversityLevelProgress.HighestUnlockedLevel;
        PlayerPrefs.SetString("nowLevel", "level" + level);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Game");
    }

    private void OpenLevelSelect()
    {
        SceneManager.LoadScene("UniversityLevelSelect");
    }

    private void ExitGame()
    {
        Application.Quit();
        Debug.Log("USC Angry Birds: application exit requested.");
    }
}
