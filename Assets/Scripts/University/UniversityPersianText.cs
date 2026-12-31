using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// شکل‌دهی پایه حروف فارسی برای Text قدیمی Unity و ابزار ساخت رابط کاربری.
/// </summary>
public static class UniversityPersianText
{
    private struct Forms
    {
        public char Isolated;
        public char Final;
        public char Initial;
        public char Medial;
        public bool JoinLeft;

        public Forms(char isolated, char final, char initial, char medial, bool joinLeft)
        {
            Isolated = isolated;
            Final = final;
            Initial = initial;
            Medial = medial;
            JoinLeft = joinLeft;
        }
    }

    private static readonly Dictionary<char, Forms> Map = new Dictionary<char, Forms>();

    static UniversityPersianText()
    {
        Add('ء', '\uFE80', '\uFE80', '\uFE80', '\uFE80', false);
        Add('آ', '\uFE81', '\uFE82', '\uFE81', '\uFE82', false);
        Add('ا', '\uFE8D', '\uFE8E', '\uFE8D', '\uFE8E', false);
        Add('أ', '\uFE83', '\uFE84', '\uFE83', '\uFE84', false);
        Add('إ', '\uFE87', '\uFE88', '\uFE87', '\uFE88', false);
        Add('ؤ', '\uFE85', '\uFE86', '\uFE85', '\uFE86', false);
        Add('ئ', '\uFE89', '\uFE8A', '\uFE8B', '\uFE8C', true);
        Add('ب', '\uFE8F', '\uFE90', '\uFE91', '\uFE92', true);
        Add('پ', '\uFB56', '\uFB57', '\uFB58', '\uFB59', true);
        Add('ت', '\uFE95', '\uFE96', '\uFE97', '\uFE98', true);
        Add('ث', '\uFE99', '\uFE9A', '\uFE9B', '\uFE9C', true);
        Add('ج', '\uFE9D', '\uFE9E', '\uFE9F', '\uFEA0', true);
        Add('چ', '\uFB7A', '\uFB7B', '\uFB7C', '\uFB7D', true);
        Add('ح', '\uFEA1', '\uFEA2', '\uFEA3', '\uFEA4', true);
        Add('خ', '\uFEA5', '\uFEA6', '\uFEA7', '\uFEA8', true);
        Add('د', '\uFEA9', '\uFEAA', '\uFEA9', '\uFEAA', false);
        Add('ذ', '\uFEAB', '\uFEAC', '\uFEAB', '\uFEAC', false);
        Add('ر', '\uFEAD', '\uFEAE', '\uFEAD', '\uFEAE', false);
        Add('ز', '\uFEAF', '\uFEB0', '\uFEAF', '\uFEB0', false);
        Add('ژ', '\uFB8A', '\uFB8B', '\uFB8A', '\uFB8B', false);
        Add('س', '\uFEB1', '\uFEB2', '\uFEB3', '\uFEB4', true);
        Add('ش', '\uFEB5', '\uFEB6', '\uFEB7', '\uFEB8', true);
        Add('ص', '\uFEB9', '\uFEBA', '\uFEBB', '\uFEBC', true);
        Add('ض', '\uFEBD', '\uFEBE', '\uFEBF', '\uFEC0', true);
        Add('ط', '\uFEC1', '\uFEC2', '\uFEC3', '\uFEC4', true);
        Add('ظ', '\uFEC5', '\uFEC6', '\uFEC7', '\uFEC8', true);
        Add('ع', '\uFEC9', '\uFECA', '\uFECB', '\uFECC', true);
        Add('غ', '\uFECD', '\uFECE', '\uFECF', '\uFED0', true);
        Add('ف', '\uFED1', '\uFED2', '\uFED3', '\uFED4', true);
        Add('ق', '\uFED5', '\uFED6', '\uFED7', '\uFED8', true);
        Add('ک', '\uFB8E', '\uFB8F', '\uFB90', '\uFB91', true);
        Add('گ', '\uFB92', '\uFB93', '\uFB94', '\uFB95', true);
        Add('ل', '\uFEDD', '\uFEDE', '\uFEDF', '\uFEE0', true);
        Add('م', '\uFEE1', '\uFEE2', '\uFEE3', '\uFEE4', true);
        Add('ن', '\uFEE5', '\uFEE6', '\uFEE7', '\uFEE8', true);
        Add('و', '\uFEE9', '\uFEEA', '\uFEE9', '\uFEEA', false);
        Add('ه', '\uFEEB', '\uFEEC', '\uFEED', '\uFEEE', true);
        Add('ة', '\uFE93', '\uFE94', '\uFE93', '\uFE94', false);
        Add('ی', '\uFEF1', '\uFEF2', '\uFEF3', '\uFEF4', true);
        Add('ي', '\uFEF1', '\uFEF2', '\uFEF3', '\uFEF4', true);
    }

    private static void Add(char source, char isolated, char final, char initial, char medial, bool joinLeft)
    {
        Map[source] = new Forms(isolated, final, initial, medial, joinLeft);
    }

    public static string Shape(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        char[] chars = text.ToCharArray();
        char[] shaped = new char[chars.Length];

        // Shape Arabic/Persian letters in their logical order first.
        for (int i = 0; i < chars.Length; i++)
        {
            Forms current;
            if (!Map.TryGetValue(chars[i], out current))
            {
                shaped[i] = chars[i];
                continue;
            }

            bool joinPrevious = false;
            bool joinNext = false;

            if (i > 0)
            {
                Forms previous;
                joinPrevious = Map.TryGetValue(chars[i - 1], out previous) && previous.JoinLeft;
            }

            if (i < chars.Length - 1)
                joinNext = current.JoinLeft && Map.ContainsKey(chars[i + 1]);

            if (joinPrevious && joinNext) shaped[i] = current.Medial;
            else if (joinPrevious) shaped[i] = current.Final;
            else if (joinNext) shaped[i] = current.Initial;
            else shaped[i] = current.Isolated;
        }

        // Reverse RTL runs but keep Latin words and every digit sequence in its
        // original order. Reversing the whole line would turn e.g. 12 into 21.
        List<VisualRun> runs = new List<VisualRun>();
        StringBuilder runText = new StringBuilder();
        bool runIsLtr = false;
        bool directionKnown = false;

        for (int i = 0; i < shaped.Length; i++)
        {
            int direction = GetDirection(chars[i]);
            if (direction != 0)
            {
                bool nextIsLtr = direction > 0;
                if (!directionKnown)
                {
                    runIsLtr = nextIsLtr;
                    directionKnown = true;
                }
                else if (nextIsLtr != runIsLtr)
                {
                    runs.Add(new VisualRun(runText.ToString(), runIsLtr));
                    runText.Length = 0;
                    runIsLtr = nextIsLtr;
                }
            }

            // Neutral characters (spaces and punctuation) stay with the run
            // immediately before them instead of reversing every English word.
            runText.Append(shaped[i]);
        }

        if (runText.Length > 0)
            runs.Add(new VisualRun(runText.ToString(), runIsLtr));

        StringBuilder visualText = new StringBuilder();
        for (int i = runs.Count - 1; i >= 0; i--)
        {
            string value = runs[i].Text;
            if (runs[i].IsLeftToRight)
            {
                visualText.Append(value);
            }
            else
            {
                for (int j = value.Length - 1; j >= 0; j--)
                    visualText.Append(value[j]);
            }
        }

        return visualText.ToString();
    }

    private struct VisualRun
    {
        public string Text;
        public bool IsLeftToRight;

        public VisualRun(string text, bool isLeftToRight)
        {
            Text = text;
            IsLeftToRight = isLeftToRight;
        }
    }

    private static int GetDirection(char value)
    {
        // Unicode digits (including Arabic-Indic/Persian digits) remain LTR.
        if (char.IsDigit(value)) return 1;
        if (!char.IsLetter(value)) return 0;

        bool isArabicOrHebrew =
            (value >= '\u0590' && value <= '\u08FF') ||
            (value >= '\uFB1D' && value <= '\uFDFF') ||
            (value >= '\uFE70' && value <= '\uFEFF');

        return isArabicOrHebrew ? -1 : 1;
    }
}

/// <summary>
/// ابزار مشترک ساخت Canvas، دکمه‌ها و متن‌ها برای صحنه‌های نسخه دانشگاهی.
/// </summary>
public static class UniversityUIFactory
{
    private static Sprite whiteSprite;

    private static Sprite WhiteSprite
    {
        get
        {
            if (whiteSprite == null)
                whiteSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
            return whiteSprite;
        }
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;

        GameObject eventSystem = new GameObject("EventSystem",
            typeof(EventSystem), typeof(StandaloneInputModule));
        eventSystem.name = "EventSystem";
    }

    public static Canvas CreateCanvas(string name)
    {
        EnsureEventSystem();

        GameObject root = new GameObject(name,
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        scaler.referencePixelsPerUnit = 100f;

        return canvas;
    }

    public static Image AddImage(Transform parent, string name, Vector2 position, Vector2 size, Color color, Sprite sprite = null)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = go.GetComponent<Image>();
        image.sprite = sprite != null ? sprite : WhiteSprite;
        image.color = color;
        image.preserveAspect = sprite != null;
        image.raycastTarget = false;
        return image;
    }

    public static Text AddText(Transform parent, string name, Vector2 position, Vector2 size,
                               string value, int fontSize, Color color, bool persian = true)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.supportRichText = false;
        text.raycastTarget = false;
        text.text = persian ? UniversityPersianText.Shape(value) : value;
        return text;
    }

    public static Button AddButton(Transform parent, string name, Vector2 position, Vector2 size,
                                   string label, Color color, System.Action action)
    {
        GameObject go = new GameObject(name,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = go.GetComponent<Image>();
        image.sprite = WhiteSprite;
        image.color = color;
        image.raycastTarget = true;

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.18f);
        colors.pressedColor = Color.Lerp(color, Color.black, 0.12f);
        colors.disabledColor = new Color(color.r, color.g, color.b, 0.42f);
        button.colors = colors;

        if (!string.IsNullOrEmpty(label))
            AddText(go.transform, "Label", Vector2.zero, size - new Vector2(16, 8),
                label, 27, Color.white, true);

        if (action != null)
            button.onClick.AddListener(delegate { action(); });

        return button;
    }
}
