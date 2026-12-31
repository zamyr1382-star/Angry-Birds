using UnityEngine;

/// <summary>
/// مرحله انتخاب‌شده را از Resources بارگذاری می‌کند.
/// در اولین اجرای بازی، مرحله اول به‌صورت پیش‌فرض انتخاب می‌شود.
/// </summary>
public class Loadlevel : MonoBehaviour
{
    private void Awake()
    {
        string levelKey = PlayerPrefs.GetString("nowLevel", "level1");
        if (string.IsNullOrEmpty(levelKey))
            levelKey = "level1";

        GameObject levelPrefab = Resources.Load<GameObject>(levelKey);
        if (levelPrefab == null)
        {
            Debug.LogError("Level prefab not found in Resources: " + levelKey + ". Loading level1 instead.");
            levelKey = "level1";
            PlayerPrefs.SetString("nowLevel", levelKey);
            levelPrefab = Resources.Load<GameObject>(levelKey);
        }

        if (levelPrefab != null)
            Instantiate(levelPrefab);
        else
            Debug.LogError("The fallback prefab Resources/level1.prefab is missing.");
    }
}
