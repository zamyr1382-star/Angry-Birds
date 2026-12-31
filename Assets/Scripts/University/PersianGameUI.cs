using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// نگاشت متن‌های UI قدیمی Unity به متن فارسی.
/// این اسکریپت جایگزین سیستم پرتاب یا مدیریت مرحله پروژه پایه نیست.
/// </summary>
public sealed class PersianGameUI : MonoBehaviour
{
    [Serializable]
    public sealed class TextEntry
    {
        public Text target;
        [TextArea] public string persianText;
    }

    [SerializeField] private List<TextEntry> entries = new List<TextEntry>();

    private void Awake()
    {
        ApplyPersianTexts();
    }

    public void ApplyPersianTexts()
    {
        foreach (TextEntry entry in entries)
        {
            if (entry == null || entry.target == null)
                continue;

            entry.target.text = entry.persianText;
            entry.target.alignment = TextAnchor.MiddleCenter;
        }
    }
}
