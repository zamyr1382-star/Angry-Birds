using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// کنترل چرخه پرتاب، تعویض پرنده، برد/باخت و ذخیره پیشرفت.
/// منطق SpringJoint2D و فیزیک پرتاب در Bird.cs حفظ شده است.
/// </summary>
public class GameManager : MonoBehaviour
{
    public List<Bird> birds = new List<Bird>();
    public List<Pig> pigs = new List<Pig>();
    public static GameManager _instance;

    private Vector3 originPos;
    public GameObject win;
    public GameObject lose;
    public GameObject[] stars;
    private int starsNum;
    private bool resultLocked;
    private bool starsRoutineStarted;

    public int totalNum = 8;

    public bool IsWon { get; private set; }
    public bool IsLost { get; private set; }
    public int StarsEarned { get { return starsNum; } }
    public int RemainingBirds { get { return birds == null ? 0 : birds.Count; } }
    public int RemainingPigs { get { return pigs == null ? 0 : pigs.Count; } }

    public int CurrentLevel
    {
        get
        {
            string key = PlayerPrefs.GetString("nowLevel", "level1");
            int number;
            if (key.StartsWith("level") && int.TryParse(key.Substring(5), out number))
                return Mathf.Clamp(number, 1, UniversityLevelProgress.LevelCount);
            return 1;
        }
    }

    private void Awake()
    {
        _instance = this;
        if (birds == null) birds = new List<Bird>();
        if (pigs == null) pigs = new List<Pig>();

        if (birds.Count > 0 && birds[0] != null)
            originPos = birds[0].transform.position;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        InitializeBirds();
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
        Time.timeScale = 1f;
    }

    private void InitializeBirds()
    {
        if (birds == null) return;

        for (int i = birds.Count - 1; i >= 0; i--)
        {
            Bird bird = birds[i];
            if (bird == null)
            {
                birds.RemoveAt(i);
                continue;
            }

            bool isCurrent = i == 0;
            bird.enabled = isCurrent;
            bird.canMove = isCurrent;

            if (bird.sp != null)
                bird.sp.enabled = isCurrent;

            SpriteRenderer sprite = bird.GetComponent<SpriteRenderer>();
            if (sprite != null)
                sprite.enabled = true;

            Rigidbody2D body = bird.GetComponent<Rigidbody2D>();
            if (isCurrent)
            {
                bird.transform.position = originPos;
                if (body != null)
                {
                    body.velocity = Vector2.zero;
                    body.angularVelocity = 0f;
                }
            }
        }
    }

    public void NextBird()
    {
        if (resultLocked) return;

        if (pigs == null || pigs.Count == 0)
        {
            FinishWin();
            return;
        }

        if (birds == null || birds.Count == 0)
        {
            FinishLose();
            return;
        }

        InitializeBirds();
    }

    private void FinishWin()
    {
        if (resultLocked) return;
        resultLocked = true;
        IsWon = true;
        if (win != null) win.SetActive(true);
        ShowStars();
    }

    private void FinishLose()
    {
        if (resultLocked) return;
        resultLocked = true;
        IsLost = true;
        if (lose != null) lose.SetActive(true);
    }

    public void ShowStars()
    {
        if (!IsWon || starsRoutineStarted) return;

        starsRoutineStarted = true;
        starsNum = Mathf.Clamp(RemainingBirds + 1, 1, 3);
        if (stars != null && stars.Length > 0)
            starsNum = Mathf.Min(starsNum, stars.Length);

        StartCoroutine(ShowStarsRoutine());
    }

    private IEnumerator ShowStarsRoutine()
    {
        if (stars != null)
        {
            for (int i = 0; i < starsNum && i < stars.Length; i++)
            {
                if (stars[i] != null) stars[i].SetActive(true);
                yield return new WaitForSecondsRealtime(0.18f);
            }
        }

        SaveData();
    }

    public void SaveData()
    {
        if (!IsWon || starsNum <= 0) return;

        string levelKey = PlayerPrefs.GetString("nowLevel", "level1");
        if (string.IsNullOrEmpty(levelKey)) levelKey = "level1";

        int oldStars = PlayerPrefs.GetInt(levelKey, 0);
        if (starsNum > oldStars)
            PlayerPrefs.SetInt(levelKey, starsNum);

        int sum = 0;
        for (int i = 1; i <= UniversityLevelProgress.LevelCount; i++)
            sum += PlayerPrefs.GetInt("level" + i, 0);

        PlayerPrefs.SetInt("totalNum", sum);

        int completedLevel;
        if (levelKey.StartsWith("level") &&
            int.TryParse(levelKey.Substring(5), out completedLevel))
        {
            UniversityLevelProgress.CompleteLevel(completedLevel, starsNum);
        }

        PlayerPrefs.Save();
    }

    public void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void Home()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
