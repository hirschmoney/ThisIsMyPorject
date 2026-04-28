using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CompassUI : MonoBehaviour
{
    [Header("Compass Settings")]
    public float compassSize = 80f;
    public Color backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.85f);
    public Color arrowColor = new Color(1f, 0.85f, 0f, 1f);
    public Color labelColor = Color.white;

    private RectTransform arrowTransform;

    void Start()
    {
        BuildCompass();
        WindSystem.OnWindChanged += UpdateArrow;
    }

    void OnDestroy()
    {
        WindSystem.OnWindChanged -= UpdateArrow;
    }

    void BuildCompass()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();

        // --- Background circle ---
        GameObject bg = new GameObject("CompassBackground");
        bg.transform.SetParent(canvas.transform, false);
        RectTransform bgRect = bg.AddComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(compassSize, compassSize);
        bgRect.anchorMin = new Vector2(1, 1);
        bgRect.anchorMax = new Vector2(1, 1);
        bgRect.pivot = new Vector2(1, 1);
        bgRect.anchoredPosition = new Vector2(-15, -15);
        Image bgImage = bg.AddComponent<Image>();
        bgImage.color = backgroundColor;
        bgImage.sprite = CreateCircleSprite();

        // --- Cardinal labels ---
        string[] labels = { "N", "E", "S", "W" };
        Vector2[] positions = {
            new Vector2(0, compassSize * 0.35f),
            new Vector2(compassSize * 0.35f, 0),
            new Vector2(0, -compassSize * 0.35f),
            new Vector2(-compassSize * 0.35f, 0)
        };

        foreach (var (label, pos) in System.Linq.Enumerable.Zip(
            labels, positions, (l, p) => (l, p)))
        {
            GameObject labelObj = new GameObject(label);
            labelObj.transform.SetParent(bg.transform, false);
            RectTransform labelRect = labelObj.AddComponent<RectTransform>();
            labelRect.sizeDelta = new Vector2(20, 20);
            labelRect.anchoredPosition = pos;
            TextMeshProUGUI tmp = labelObj.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 10;
            tmp.color = labelColor;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontStyle = FontStyles.Bold;
        }

        // --- Arrow container for rotating ---
        GameObject arrowContainer = new GameObject("ArrowContainer");
        arrowContainer.transform.SetParent(bg.transform, false);
        arrowTransform = arrowContainer.AddComponent<RectTransform>();
        arrowTransform.sizeDelta = new Vector2(compassSize, compassSize);
        arrowTransform.anchoredPosition = Vector2.zero;

        // --- Arrow head (bright, points in wind direction) ---
        GameObject arrowHead = new GameObject("ArrowHead");
        arrowHead.transform.SetParent(arrowContainer.transform, false);
        RectTransform headRect = arrowHead.AddComponent<RectTransform>();
        headRect.sizeDelta = new Vector2(16, 16);
        headRect.anchoredPosition = new Vector2(0, compassSize * 0.2f);
        TextMeshProUGUI headText = arrowHead.AddComponent<TextMeshProUGUI>();
        headText.text = "▲";
        headText.fontSize = 18;
        headText.color = arrowColor;
        headText.alignment = TextAlignmentOptions.Center;

        // --- Arrow shaft ---
        GameObject shaft = new GameObject("ArrowShaft");
        shaft.transform.SetParent(arrowContainer.transform, false);
        RectTransform shaftRect = shaft.AddComponent<RectTransform>();
        shaftRect.sizeDelta = new Vector2(3, compassSize * 0.3f);
        shaftRect.anchoredPosition = new Vector2(0, 0);
        Image shaftImage = shaft.AddComponent<Image>();
        shaftImage.color = arrowColor;

        // --- Arrow tail (small circle, clearly different from head) ---
        GameObject tail = new GameObject("ArrowTail");
        tail.transform.SetParent(arrowContainer.transform, false);
        RectTransform tailRect = tail.AddComponent<RectTransform>();
        tailRect.sizeDelta = new Vector2(7, 7);
        tailRect.anchoredPosition = new Vector2(0, -compassSize * 0.18f);
        Image tailImage = tail.AddComponent<Image>();
        tailImage.color = new Color(arrowColor.r, arrowColor.g, arrowColor.b, 0.5f);
        tailImage.sprite = CreateCircleSprite();
    }

    Sprite CreateCircleSprite()
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size);
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tex.SetPixel(x, y, Vector2.Distance(new Vector2(x, y), center)
                    <= radius ? Color.white : Color.clear);

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    void UpdateArrow(float angle)
    {
        if (arrowTransform != null)
            arrowTransform.rotation = Quaternion.Euler(0f, 0f, -angle);
    }
}