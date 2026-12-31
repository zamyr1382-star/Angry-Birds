using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// رابط فارسی داخل مرحله، پنل توقف و پنل نتیجه.
/// Canvas قدیمی هر مرحله پنهان می‌شود؛ GameManager و اجزای فیزیک دست‌نخورده می‌مانند.
/// </summary>
public sealed class UniversityInGameUI : MonoBehaviour
{
    private GameManager manager;
    private Canvas canvas;
    private Text birdsText;
    private GameObject pausePanel;
    private GameObject resultPanel;
    private bool resultShown;

    private void Start()
    {
        StartCoroutine(InitializeAfterLevelLoad());
    }

    private IEnumerator InitializeAfterLevelLoad()
    {
        yield return null;
        manager = FindObjectOfType<GameManager>();

        if (manager == null)
        {
            Debug.LogError("UniversityInGameUI could not find GameManager in the loaded level prefab.");
            yield break;
        }

        Canvas[] legacyCanvases = manager.GetComponentsInChildren<Canvas>(true);
        for (int i = 0; i < legacyCanvases.Length; i++)
            if (legacyCanvases[i] != null) legacyCanvases[i].gameObject.SetActive(false);

        canvas = UniversityUIFactory.CreateCanvas("USC Gameplay UI");
        BuildHud();
    }

    private void BuildHud()
    {
        Transform root = canvas.transform;

        UniversityUIFactory.AddImage(root, "Top HUD",
            new Vector2(0, 395), new Vector2(1120, 74),
            new Color(0.06f, 0.15f, 0.22f, 0.92f));

        UniversityUIFactory.AddText(root, "Level Label",
            new Vector2(-365, 395), new Vector2(250, 52),
            "مرحله " + manager.CurrentLevel, 26, Color.white);

        birdsText = UniversityUIFactory.AddText(root, "Birds Remaining",
            new Vector2(-45, 395), new Vector2(380, 52),
            "پرنده‌های باقی‌مانده: " + manager.RemainingBirds, 24, Color.white);

        UniversityUIFactory.AddButton(root, "Pause Button",
            new Vector2(560, 395), new Vector2(150, 58),
            "مکث", new Color(0.83f, 0.49f, 0.17f, 1f), ShowPausePanel);

        UniversityUIFactory.AddText(root, "Hint",
            new Vector2(0, -405), new Vector2(850, 42),
            "پرنده را از تیرکمان بکشید و رها کنید؛ برای مهارت ویژه هنگام پرواز کلیک کنید.",
            18, new Color(1f, 1f, 1f, 0.94f));
    }

    private void Update()
    {
        if (manager == null) return;

        if (birdsText != null)
            birdsText.text = UniversityPersianText.Shape("پرنده‌های باقی‌مانده: " + manager.RemainingBirds);

        if (!resultShown && (manager.IsWon || manager.IsLost))
            ShowResultPanel(manager.IsWon);
    }

    private void ShowPausePanel()
    {
        if (resultShown || pausePanel != null) return;

        Time.timeScale = 0f;
        pausePanel = CreateOverlayPanel("Pause Panel", "بازی متوقف شد");

        UniversityUIFactory.AddButton(pausePanel.transform, "Resume",
            new Vector2(0, 65), new Vector2(350, 64),
            "ادامه بازی", new Color(0.15f, 0.48f, 0.39f, 1f), ResumeGame);

        UniversityUIFactory.AddButton(pausePanel.transform, "Retry",
            new Vector2(0, -15), new Vector2(350, 64),
            "شروع دوباره", new Color(0.82f, 0.48f, 0.16f, 1f), RetryLevel);

        UniversityUIFactory.AddButton(pausePanel.transform, "Level Select",
            new Vector2(0, -95), new Vector2(350, 64),
            "انتخاب مرحله", new Color(0.20f, 0.34f, 0.43f, 1f), OpenLevelSelect);
    }

    private GameObject CreateOverlayPanel(string name, string title)
    {
        UniversityUIFactory.AddImage(canvas.transform, name + " Dim",
            Vector2.zero, new Vector2(1800, 1100), new Color(0.02f, 0.05f, 0.08f, 0.70f));

        Image panel = UniversityUIFactory.AddImage(canvas.transform, name,
            Vector2.zero, new Vector2(620, 480), new Color(0.08f, 0.19f, 0.25f, 0.98f));

        UniversityUIFactory.AddText(panel.transform, "Panel Title",
            new Vector2(0, 170), new Vector2(560, 75), title, 42, Color.white);

        return panel.gameObject;
    }

    private void ShowResultPanel(bool won)
    {
        resultShown = true;
        Time.timeScale = 0f;
        resultPanel = CreateOverlayPanel("Result Panel", won ? "مرحله با موفقیت تمام شد" : "این بار نشد؛ دوباره تلاش کن");

        if (won)
        {
            string rating = "";
            for (int i = 0; i < manager.StarsEarned; i++) rating += "★ ";
            UniversityUIFactory.AddText(resultPanel.transform, "Earned Stars",
                new Vector2(0, 95), new Vector2(500, 65), rating.Trim(), 42,
                new Color(1f, 0.82f, 0.24f, 1f));

            UniversityUIFactory.AddButton(resultPanel.transform, "Next Level",
                new Vector2(0, 15), new Vector2(370, 60),
                manager.CurrentLevel >= UniversityLevelProgress.LevelCount ? "پایان بازی" : "مرحله بعد",
                new Color(0.15f, 0.48f, 0.39f, 1f), NextLevel);
        }

        UniversityUIFactory.AddButton(resultPanel.transform, "Retry Level",
            new Vector2(0, -65), new Vector2(370, 60),
            "شروع دوباره", new Color(0.82f, 0.48f, 0.16f, 1f), RetryLevel);

        UniversityUIFactory.AddButton(resultPanel.transform, "Return to Levels",
            new Vector2(0, -145), new Vector2(370, 60),
            "بازگشت به مراحل", new Color(0.20f, 0.34f, 0.43f, 1f), OpenLevelSelect);
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) Destroy(pausePanel);
        pausePanel = null;
    }

    private void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    private void NextLevel()
    {
        if (manager != null) manager.SaveData();

        int next = manager == null ? UniversityLevelProgress.HighestUnlockedLevel : manager.CurrentLevel + 1;
        if (next > UniversityLevelProgress.LevelCount)
        {
            SceneManager.LoadScene("MainMenu");
            return;
        }

        PlayerPrefs.SetString("nowLevel", "level" + next);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    private void OpenLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("UniversityLevelSelect");
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
