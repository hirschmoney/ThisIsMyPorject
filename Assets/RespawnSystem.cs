using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RespawnSystem : MonoBehaviour
{
    [Header("Respawn Settings")]
    public float fadeOutDuration = 1f;
    public float blackScreenDuration = 1.5f;
    public float fadeInDuration = 1f;

    private CanvasGroup fadeCanvasGroup;
    private CheckpointSystem checkpointSystem;
    private ShipController shipController;
    private Rigidbody shipRigidbody;
    private bool isRespawning = false;

    void Start()
    {
        checkpointSystem = FindFirstObjectByType<CheckpointSystem>();
        shipController = FindFirstObjectByType<ShipController>();
        shipRigidbody = shipController.GetComponent<Rigidbody>();
        BuildFadeScreen();
    }

    void BuildFadeScreen()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();

        // --- Full screen black overlay ---
        GameObject fadeObj = new GameObject("FadeScreen");
        fadeObj.transform.SetParent(canvas.transform, false);
        RectTransform fadeRect = fadeObj.AddComponent<RectTransform>();
        fadeRect.anchorMin = Vector2.zero;
        fadeRect.anchorMax = Vector2.one;
        fadeRect.sizeDelta = Vector2.zero;
        Image fadeImage = fadeObj.AddComponent<Image>();
        fadeImage.color = Color.black;
        fadeCanvasGroup = fadeObj.AddComponent<CanvasGroup>();
        fadeCanvasGroup.alpha = 0f;

        // Make sure it renders on top of everything
        fadeObj.transform.SetAsLastSibling();
    }

    public void TriggerRespawn()
    {
        if (!isRespawning)
            StartCoroutine(RespawnSequence());
    }

    IEnumerator RespawnSequence()
    {
        isRespawning = true;

        // Freeze ship during respawn
        shipRigidbody.linearVelocity = Vector3.zero;
        shipRigidbody.angularVelocity = Vector3.zero;

        // Fade to black
        float elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            fadeCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeOutDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        fadeCanvasGroup.alpha = 1f;

        // Stay black
        yield return new WaitForSeconds(blackScreenDuration);

        // Teleport ship to last checkpoint
        if (checkpointSystem != null)
        {
            shipController.transform.position = checkpointSystem.GetLastCheckpointPosition();
            shipController.transform.rotation = checkpointSystem.GetLastCheckpointRotation();
        }

        // Reset ship inputs
        shipController.ResetInputs();
        shipRigidbody.linearVelocity = Vector3.zero;
        shipRigidbody.angularVelocity = Vector3.zero;

        // Fade back in
        elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            fadeCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeInDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        fadeCanvasGroup.alpha = 0f;

        isRespawning = false;
    }
}