using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Settings")]
    public string gameSceneName = "FullSailGame";
    public Color backgroundColor = new Color(0.05f, 0.1f, 0.2f, 1f);
    public Color buttonColor = new Color(0.1f, 0.4f, 0.6f, 1f);
    public Color titleColor = new Color(1f, 0.85f, 0f, 1f);
    public Color buttonTextColor = Color.white;

    void Start()
    {
        BuildMainMenu();
    }

    void BuildMainMenu()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();

        // --- Background ---
        GameObject bg = new GameObject("MenuBackground");
        bg.transform.SetParent(canvas.transform, false);
        RectTransform bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Image bgImage = bg.AddComponent<Image>();
        bgImage.color = backgroundColor;

        // --- Game Title ---
        GameObject title = new GameObject("GameTitle");
        title.transform.SetParent(bg.transform, false);
        RectTransform titleRect = title.AddComponent<RectTransform>();
        titleRect.sizeDelta = new Vector2(800, 120);
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0, 100);
        TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
        titleText.text = "FULL SAIL";
        titleText.fontSize = 90;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = titleColor;
        titleText.alignment = TextAlignmentOptions.Center;

        // --- Subtitle ---
        GameObject subtitle = new GameObject("Subtitle");
        subtitle.transform.SetParent(bg.transform, false);
        RectTransform subtitleRect = subtitle.AddComponent<RectTransform>();
        subtitleRect.sizeDelta = new Vector2(600, 50);
        subtitleRect.anchorMin = new Vector2(0.5f, 0.5f);
        subtitleRect.anchorMax = new Vector2(0.5f, 0.5f);
        subtitleRect.anchoredPosition = new Vector2(0, 20);
        TextMeshProUGUI subtitleText = subtitle.AddComponent<TextMeshProUGUI>();
        subtitleText.text = "A TWO PLAYER SAILING RACE";
        subtitleText.fontSize = 24;
        subtitleText.color = new Color(0.8f, 0.8f, 0.8f, 1f);
        subtitleText.alignment = TextAlignmentOptions.Center;

        // --- Start Race Button ---
        GameObject startBtn = new GameObject("StartButton");
        startBtn.transform.SetParent(bg.transform, false);
        RectTransform startRect = startBtn.AddComponent<RectTransform>();
        startRect.sizeDelta = new Vector2(280, 70);
        startRect.anchorMin = new Vector2(0.5f, 0.5f);
        startRect.anchorMax = new Vector2(0.5f, 0.5f);
        startRect.anchoredPosition = new Vector2(0, -80);
        Image startImage = startBtn.AddComponent<Image>();
        startImage.color = buttonColor;
        startImage.sprite = CreateRoundedSprite();
        Button startButton = startBtn.AddComponent<Button>();
        startButton.targetGraphic = startImage;

        // Button hover color
        ColorBlock colors = startButton.colors;
        colors.highlightedColor = new Color(0.15f, 0.55f, 0.8f, 1f);
        colors.pressedColor = new Color(0.05f, 0.3f, 0.5f, 1f);
        startButton.colors = colors;

        // Button text
        GameObject startText = new GameObject("StartText");
        startText.transform.SetParent(startBtn.transform, false);
        RectTransform startTextRect = startText.AddComponent<RectTransform>();
        startTextRect.sizeDelta = new Vector2(260, 60);
        startTextRect.anchoredPosition = Vector2.zero;
        TextMeshProUGUI startTMP = startText.AddComponent<TextMeshProUGUI>();
        startTMP.text = "START RACE";
        startTMP.fontSize = 28;
        startTMP.fontStyle = FontStyles.Bold;
        startTMP.color = buttonTextColor;
        startTMP.alignment = TextAlignmentOptions.Center;

        // Button click
        startButton.onClick.AddListener(StartRace);

        // --- Controls hint ---
        GameObject controls = new GameObject("ControlsHint");
        controls.transform.SetParent(bg.transform, false);
        RectTransform controlsRect = controls.AddComponent<RectTransform>();
        controlsRect.sizeDelta = new Vector2(600, 80);
        controlsRect.anchorMin = new Vector2(0.5f, 0.5f);
        controlsRect.anchorMax = new Vector2(0.5f, 0.5f);
        controlsRect.anchoredPosition = new Vector2(0, -200);
        TextMeshProUGUI controlsText = controls.AddComponent<TextMeshProUGUI>();
        controlsText.text = "Player 1: A/D to steer\nPlayer 2: Left/Right Arrows to control sails";
        controlsText.fontSize = 20;
        controlsText.color = new Color(0.7f, 0.7f, 0.7f, 1f);
        controlsText.alignment = TextAlignmentOptions.Center;
    }

    Sprite CreateRoundedSprite()
    {
        int size = 128;
        int radius = 20;
        Texture2D tex = new Texture2D(size, size);

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                tex.SetPixel(x, y, IsInsideRoundedRect(x, y, size, size, radius) ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    bool IsInsideRoundedRect(int x, int y, int w, int h, int r)
    {
        if (x >= r && x <= w - r) return true;
        if (y >= r && y <= h - r) return true;
        if (Vector2.Distance(new Vector2(x, y), new Vector2(r, r)) <= r) return true;
        if (Vector2.Distance(new Vector2(x, y), new Vector2(w - r, r)) <= r) return true;
        if (Vector2.Distance(new Vector2(x, y), new Vector2(r, h - r)) <= r) return true;
        if (Vector2.Distance(new Vector2(x, y), new Vector2(w - r, h - r)) <= r) return true;
        return false;
    }

    void StartRace()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}
