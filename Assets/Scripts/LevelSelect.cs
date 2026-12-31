using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// سازگاری صفحه انتخاب مرحله قدیمی با سیستم پیشرفت هشت مرحله‌ای.
/// </summary>
public class LevelSelect : MonoBehaviour
{
    public bool isSelect = false;
    public Sprite levelBG;
    public GameObject[] stars;

    private Image image;
    private int levelNumber;

    private void Awake()
    {
        image = GetComponent<Image>();
        int.TryParse(gameObject.name, out levelNumber);
    }

    private void Start()
    {
        if (levelNumber < 1 || levelNumber > UniversityLevelProgress.LevelCount)
        {
            isSelect = false;
            gameObject.SetActive(false);
            return;
        }

        isSelect = levelNumber == 1 || UniversityLevelProgress.IsUnlocked(levelNumber);

        if (!isSelect && levelNumber > 1)
            isSelect = PlayerPrefs.GetInt("level" + (levelNumber - 1), 0) > 0;

        if (isSelect)
        {
            if (image != null && levelBG != null)
                image.overrideSprite = levelBG;

            Transform numberLabel = transform.Find("num");
            if (numberLabel != null)
                numberLabel.gameObject.SetActive(true);

            int count = Mathf.Clamp(
                Mathf.Max(UniversityLevelProgress.GetStars(levelNumber),
                          PlayerPrefs.GetInt("level" + levelNumber, 0)), 0, 3);

            if (stars != null)
            {
                for (int i = 0; i < stars.Length; i++)
                    if (stars[i] != null) stars[i].SetActive(i < count);
            }
        }
    }

    public void Selected()
    {
        if (!isSelect || levelNumber < 1) return;

        PlayerPrefs.SetString("nowLevel", "level" + levelNumber);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Game");
    }
}
