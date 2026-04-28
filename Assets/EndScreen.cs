using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndScreen : MonoBehaviour
{
    [Header("Settings")]
    public Color backgroundColor = new Color(0.05f, 0.1f, 0.2f, 1f);
    public Color titleColor = new Color(1f, 0.85f, 0f, 1f);
    public Color buttonColor = new Color(0.1f, 0.4f, 0.6f, 1f);
    public Color buttonTextColor = Color.white;
    public Color starActiveColor = new Color(1f, 0.85f, 0f, 1f);
    public Color starInactiveColor = new Color(0.3f, 0.3f, 0.3f, 1f);

    [Header("Scene Names")]
    public string gameSceneName = "FullSailGame";
    public string menuSceneName = "MainMenu";

    private GameObject endScreenObj;
    private TextMeshProUGUI timeText;
    private TextMeshProUGUI bestTimeText;
    private TextMeshProUGUI[] starTexts = new TextMeshProUGUI[3];
    private float bestTime = 0f;
    private bool hasBestTime = false;

    void Start()
    {
        BuildEndScreen();
        CheckpointSystem.OnRaceFinished += ShowEndScreen;
    }

    void OnDestroy()
    {
        CheckpointSystem.OnRaceFinished -= ShowEndScreen;
    }

    void BuildEndScreen()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();

        // --- Full screen background ---
        endScreenObj = new GameObject("EndScreen");
        endScreenObj.transform.SetParent(canvas.transform, false);
        RectTransform bgRect = endScreenObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Image bgImage = endScreenObj.AddComponent<Image>();
        bgImage.color = backgroundColor;

        // --- Title ---
        GameObject title = new GameObject("Title");
        title.transform.SetParent(endScreenObj.transform, false);
        RectTransform titleRect = title.AddComponent<RectTransform>();
        titleRect.sizeDelta = new Vector2(800, 120);
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0, 200);
        TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
        titleText.text = "RACE COMPLETE!";
        titleText.fontSize = 72;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = titleColor;
        titleText.alignment = TextAlignmentOptions.Center;

        // --- Stars ---
        string[] starSymbols = { "★", "★", "★" };
        float[] starPositions = { -80f, 0f, 80f };
        for (int i = 0; i < 3; i++)
        {
            GameObject star = new GameObject("Star" + i);
            star.transform.SetParent(endScreenObj.transform, false);
            RectTransform starRect = star.AddComponent<RectTransform>();
            starRect.sizeDelta = new Vector2(70, 70);
            starRect.anchorMin = new Vector2(0.5f, 0.5f);
            starRect.anchorMax = new Vector2(0.5f, 0.5f);
            starRect.anchoredPosition = new Vector2(starPositions[i], 100);
            starTexts[i] = star.AddComponent<TextMeshProUGUI>();
            starTexts[i].text = starSymbols[i];
            starTexts[i].fontSize = 64;
            starTexts[i].color = starInactiveColor;
            starTexts[i].alignment = TextAlignmentOptions.Center;
        }

        // --- Time Text ---
        GameObject timeObj = new GameObject("TimeText");
        timeObj.transform.SetParent(endScreenObj.transform, false);
        RectTransform timeRect = timeObj.AddComponent<RectTransform>();
        timeRect.sizeDelta = new Vector2(600, 50);
        timeRect.anchorMin = new Vector2(0.5f, 0.5f);
        timeRect.anchorMax = new Vector2(0.5f, 0.5f);
        timeRect.anchoredPosition = new Vector2(0, 20);
        timeText = timeObj.AddComponent<TextMeshProUGUI>();
        timeText.text = "Time: 0:00.00";
        timeText.fontSize = 36;
        timeText.fontStyle = FontStyles.Bold;
        timeText.color = Color.white;
        timeText.alignment = TextAlignmentOptions.Center;

        // --- Best Time Text ---
        GameObject bestTimeObj = new GameObject("BestTimeText");
        bestTimeObj.transform.SetParent(endScreenObj.transform, false);
        RectTransform bestTimeRect = bestTimeObj.AddComponent<RectTransform>();
        bestTimeRect.sizeDelta = new Vector2(600, 40);
        bestTimeRect.anchorMin = new Vector2(0.5f, 0.5f);
        bestTimeRect.anchorMax = new Vector2(0.5f, 0.5f);
        bestTimeRect.anchoredPosition = new Vector2(0, -30);
        bestTimeText = bestTimeObj.AddComponent<TextMeshProUGUI>();
        bestTimeText.text = "Best Time: --:--.--";
        bestTimeText.fontSize = 26;
        bestTimeText.color = new Color(0.8f, 0.8f, 0.8f, 1f);
        bestTimeText.alignment = TextAlignmentOptions.Center;

        // --- Play Again Button ---
        CreateButton(endScreenObj, "PLAY AGAIN", new Vector2(0, -120), PlayAgain);

        // --- Main Menu Button ---
        CreateButton(endScreenObj, "MAIN MENU", new Vector2(0, -210), GoToMainMenu);

        // Hide end screen at start
        endScreenObj.SetActive(false);
    }

    void CreateButton(GameObject parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        GameObject btn = new GameObject(label + "Button");
        btn.transform.SetParent(parent.transform, false);
        RectTransform btnRect = btn.AddComponent<RectTransform>();
        btnRect.sizeDelta = new Vector2(280, 70);
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = position;
        Image btnImage = btn.AddComponent<Image>();
        btnImage.color = buttonColor;
        btnImage.sprite = CreateRoundedSprite();
        Button button = btn.AddComponent<Button>();
        button.targetGraphic = btnImage;

        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.15f, 0.55f, 0.8f, 1f);
        colors.pressedColor = new Color(0.05f, 0.3f, 0.5f, 1f);
        button.colors = colors;

        button.onClick.AddListener(action);

        GameObject btnText = new GameObject("Text");
        btnText.transform.SetParent(btn.transform, false);
        RectTransform btnTextRect = btnText.AddComponent<RectTransform>();
        btnTextRect.sizeDelta = new Vector2(260, 60);
        btnTextRect.anchoredPosition = Vector2.zero;
        TextMeshProUGUI tmp = btnText.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 28;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = buttonTextColor;
        tmp.alignment = TextAlignmentOptions.Center;
    }

    void ShowEndScreen(float finalTime)
    {
        endScreenObj.SetActive(true);

        // Format and show time
        timeText.text = "Time: " + FormatTime(finalTime);

        // Update best time
        if (!hasBestTime || finalTime < bestTime)
        {
            bestTime = finalTime;
            hasBestTime = true;
        }
        bestTimeText.text = "Best Time: " + FormatTime(bestTime);

        // Show stars
        StartCoroutine(AnimateStars(GetStarRating(finalTime)));
    }

    int GetStarRating(float time)
    {
        // Thresholds - adjust these after playtesting
        if (time <= 60f) return 3;       // under 1 minute = 3 stars
        else if (time <= 120f) return 2; // under 2 minutes = 2 stars
        else return 1;                   // anything else = 1 star
    }

    IEnumerator AnimateStars(int starCount)
    {
        for (int i = 0; i < 3; i++)
            starTexts[i].color = starInactiveColor;

        for (int i = 0; i < starCount; i++)
        {
            yield return new WaitForSeconds(0.4f);
            starTexts[i].color = starActiveColor;
        }
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int centiseconds = Mathf.FloorToInt((time * 100f) % 100f);
        return string.Format("{0}:{1:00}.{2:00}", minutes, seconds, centiseconds);
    }

    void PlayAgain()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    void GoToMainMenu()
    {
        SceneManager.LoadScene(menuSceneName);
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
}
