using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// کنترل نقشه‌های صفحه انتخاب مرحله قدیمی؛ تعداد مراحل به هشت محدود است.
/// </summary>
public class MapSelect : MonoBehaviour
{
    public int starsNum = 0;
    private bool isSelect = false;

    public GameObject locks;
    public GameObject stars;
    public GameObject panel;
    public GameObject map;
    public Text starsText;
    public int startNum = 1;
    public int endNum = 3;

    private void Start()
    {
        int lastLevel = Mathf.Clamp(endNum, startNum, UniversityLevelProgress.LevelCount);
        int earnedStars = 0;

        for (int i = Mathf.Max(1, startNum); i <= lastLevel; i++)
            earnedStars += Mathf.Max(UniversityLevelProgress.GetStars(i), PlayerPrefs.GetInt("level" + i, 0));

        int maximumStars = Mathf.Max(0, lastLevel - startNum + 1) * 3;
        int totalStars = PlayerPrefs.GetInt("totalNum", 0);

        isSelect = totalStars >= starsNum ||
                   UniversityLevelProgress.HighestUnlockedLevel >= Mathf.Max(1, startNum);

        if (locks != null) locks.SetActive(!isSelect);
        if (stars != null) stars.SetActive(isSelect);
        if (starsText != null) starsText.text = earnedStars + "/" + maximumStars;
    }

    public void Selected()
    {
        if (!isSelect) return;
        if (panel != null) panel.SetActive(true);
        if (map != null) map.SetActive(false);
    }

    public void panelSelect()
    {
        if (panel != null) panel.SetActive(false);
        if (map != null) map.SetActive(true);
    }
}
