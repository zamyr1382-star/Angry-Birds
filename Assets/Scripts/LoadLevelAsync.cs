using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// صحنه بارگذاری قدیمی را به منوی اصلی جدید هدایت می‌کند.
/// </summary>
public class LoadLevelAsync : MonoBehaviour
{
    [SerializeField] private float delay = 1.2f;

    private void Start()
    {
        Invoke("LoadMainMenu", Mathf.Max(0f, delay));
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
}
