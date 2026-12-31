using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// کنترل سازگار پنل توقف قدیمی؛ کنترل جدید بازی در UniversityInGameUI قرار دارد.
/// </summary>
public class PausePanel : MonoBehaviour
{
    private Animator anim;
    public GameObject button;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void Pause()
    {
        if (button != null) button.SetActive(false);
        if (anim != null)
            anim.SetBool("isPause", true);
        else
            Time.timeScale = 0f;
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        if (anim != null)
            anim.SetBool("isPause", false);
        else if (button != null)
            button.SetActive(true);
    }

    public void Home()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void PauseAnimEnd()
    {
        Time.timeScale = 0f;
    }

    public void ResumeAnimEnd()
    {
        if (button != null) button.SetActive(true);
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
    }
}
