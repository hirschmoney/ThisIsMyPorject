using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RaceHUD : MonoBehaviour
{
    [Header("Settings")]
    public Color hudBackgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.75f);
    public Color timerTextColor = Color.white;
    public Color checkpointTextColor = Color.white;

    // Timer
    private float elapsedTime = 0f;
    private bool timerRunning = false;
    private TextMeshProUGUI timerText;

    // Checkpoint
    private int currentCheckpoint = 0;
    private int totalCheckpoints = 0;

    // Public access for other scripts
    public float ElapsedTime => elapsedTime;

    void Start()
    {
        BuildHUD();
    }

    void Update()
    {
        if (timerRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }

        // Start timer as soon as ship starts moving
        if (!timerRunning)
        {
            ShipController ship = FindFirstObjectByType<ShipController>();
            if (ship != null && ship.GetCurrentSpeed() > 0.1f)
                timerRunning = true;
        }
    }

    void BuildHUD()
    {
    Canvas canvas = FindFirstObjectByType<Canvas>();

    // --- Single HUD Bar ---
    GameObject hudBar = new GameObject("HUDBar");
    hudBar.transform.SetParent(canvas.transform, false);
    RectTransform hudRect = hudBar.AddComponent<RectTransform>();
    hudRect.sizeDelta = new Vector2(260, 36);
    hudRect.anchorMin = new Vector2(0.5f, 1f);
    hudRect.anchorMax = new Vector2(0.5f, 1f);
    hudRect.pivot = new Vector2(0.5f, 1f);
    hudRect.anchoredPosition = new Vector2(0, -12);
    Image hudImage = hudBar.AddComponent<Image>();
    hudImage.color = hudBackgroundColor;
    hudImage.sprite = CreateRoundedSprite();

    // --- Combined Text ---
    GameObject hudTextObj = new GameObject("HUDText");
    hudTextObj.transform.SetParent(hudBar.transform, false);
    RectTransform hudTextRect = hudTextObj.AddComponent<RectTransform>();
    hudTextRect.sizeDelta = new Vector2(250, 32);
    hudTextRect.anchoredPosition = Vector2.zero;
    timerText = hudTextObj.AddComponent<TextMeshProUGUI>();
    timerText.text = "0:00.00  (Checkpoint 0/0)";
    timerText.fontSize = 16;
    timerText.fontStyle = FontStyles.Bold;
    timerText.color = timerTextColor;
    timerText.alignment = TextAlignmentOptions.Center;
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int centiseconds = Mathf.FloorToInt((elapsedTime * 100f) % 100f);
        string time = string.Format("{0}:{1:00}.{2:00}", minutes, seconds, centiseconds);
        string checkpoint = string.Format("(Checkpoint {0}/{1})", currentCheckpoint, totalCheckpoints);
        if (timerText != null)
            timerText.text = time + " " + checkpoint;
    }

    // Called by checkpoint system
    public void SetTotalCheckpoints(int total)
    {
        totalCheckpoints = total;
        UpdateCheckpointDisplay();
    }

    public void UpdateCheckpoint(int current)
    {
        currentCheckpoint = current;
        UpdateCheckpointDisplay();
    }

    void UpdateCheckpointDisplay()
    {
       UpdateTimerDisplay();
    }

    public void StopTimer()
    {
        timerRunning = false;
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
