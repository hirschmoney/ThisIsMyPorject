using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class WindNotificationUI : MonoBehaviour
{
    [Header("Notification Settings")]
    public float notificationDuration = 2.5f;
    public float fadeDuration = 0.5f;
    public Color backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.85f);
    public Color arrowColor = new Color(1f, 0.85f, 0f, 1f);
    public Color textColor = Color.white;

    private CanvasGroup canvasGroup;
    private RectTransform notificationArrow;

    void Start()
    {
        BuildNotification();
        WindSystem.OnWindChanged += ShowNotification;
    }

    void OnDestroy()
    {
        WindSystem.OnWindChanged -= ShowNotification;
    }

    void BuildNotification()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();

        // --- Notification container ---
        GameObject notification = new GameObject("WindNotification");
        notification.transform.SetParent(canvas.transform, false);
        RectTransform notifRect = notification.AddComponent<RectTransform>();
        notifRect.sizeDelta = new Vector2(140, 180);

        // Anchor to dead center of screen
        notifRect.anchorMin = new Vector2(0.5f, 0.5f);
        notifRect.anchorMax = new Vector2(0.5f, 0.5f);
        notifRect.pivot = new Vector2(0.5f, 0.5f);
        notifRect.anchoredPosition = Vector2.zero;

        // Background
        Image bg = notification.AddComponent<Image>();
        bg.color = backgroundColor;
        bg.sprite = CreateRoundedSprite();

        // Canvas group for fading
        canvasGroup = notification.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;

        // --- "WIND SHIFT" text ---
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(notification.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.sizeDelta = new Vector2(130, 36);
        titleRect.anchoredPosition = new Vector2(0, 55);
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "WIND SHIFT";
        titleText.fontSize = 18;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = textColor;
        titleText.alignment = TextAlignmentOptions.Center;

        // --- Arrow ---
        GameObject arrow = new GameObject("NotificationArrow");
        arrow.transform.SetParent(notification.transform, false);
        notificationArrow = arrow.AddComponent<RectTransform>();
        notificationArrow.sizeDelta = new Vector2(36, 36);
        notificationArrow.anchoredPosition = new Vector2(0, -10);
        TextMeshProUGUI arrowText = arrow.AddComponent<TextMeshProUGUI>();
        arrowText.text = "▲";
        arrowText.fontSize = 42;
        arrowText.color = arrowColor;
        arrowText.alignment = TextAlignmentOptions.Center;

        // --- Degree text ---
        GameObject degreeObj = new GameObject("DegreeText");
        degreeObj.transform.SetParent(notification.transform, false);
        RectTransform degreeRect = degreeObj.AddComponent<RectTransform>();
        degreeRect.sizeDelta = new Vector2(130, 30);
        degreeRect.anchoredPosition = new Vector2(0, -70);
        TextMeshProUGUI degreeText = degreeObj.AddComponent<TextMeshProUGUI>();
        degreeText.text = "0°";
        degreeText.fontSize = 16;
        degreeText.color = textColor;
        degreeText.alignment = TextAlignmentOptions.Center;
        degreeText.name = "DegreeText";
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
                if (IsInsideRoundedRect(x, y, size, size, radius))
                    tex.SetPixel(x, y, Color.white);
                else
                    tex.SetPixel(x, y, Color.clear);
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

    void ShowNotification(float angle)
    {
        if (notificationArrow != null)
            notificationArrow.rotation = Quaternion.Euler(0f, 0f, -angle);

        Transform degreeTransform = notificationArrow.parent.Find("DegreeText");
        if (degreeTransform != null)
        {
            TextMeshProUGUI degreeText = degreeTransform.GetComponent<TextMeshProUGUI>();
            if (degreeText != null)
                degreeText.text = angle + "°";
        }

        StartCoroutine(FadeNotification());
    }

    IEnumerator FadeNotification()
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(notificationDuration);

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 0f;
    }
}