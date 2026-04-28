using UnityEngine;
using UnityEngine.InputSystem;

public class SailController : MonoBehaviour
{
    [Header("Sail Settings")]
    public float sailAdjustSpeed = 60f;
    public float maxSailAngle = 90f;

    [Header("Rotation Axis")]
    public bool rotateOnY = true; // Y axis for vertical sails

    private float currentSailAngle = 0f;
    private WindSystem windSystem;
    private ShipController shipController;

    void Start()
    {
        windSystem = FindFirstObjectByType<WindSystem>();
        shipController = GetComponentInParent<ShipController>();
    }

    void Update()
    {
        HandleSailInput();
        UpdateSpeedModifier();
    }

    void HandleSailInput()
    {
        float sailInput = 0f;
        if (Keyboard.current.leftArrowKey.isPressed) sailInput = -1f;
        if (Keyboard.current.rightArrowKey.isPressed) sailInput = 1f;

        currentSailAngle += sailInput * sailAdjustSpeed * Time.deltaTime;
        currentSailAngle = Mathf.Clamp(currentSailAngle, -maxSailAngle, maxSailAngle);

        // Rotate the sail object
        if (rotateOnY)
            transform.localEulerAngles = new Vector3(
                transform.localEulerAngles.x,
                currentSailAngle,
                transform.localEulerAngles.z
            );
    }

    void UpdateSpeedModifier()
{
    if (windSystem == null || shipController == null) return;

    // Get wind direction as a Vector3
    float windAngleRad = windSystem.GetCurrentWindAngle() * Mathf.Deg2Rad;
    Vector3 windDirection = new Vector3(Mathf.Sin(windAngleRad), 0f, Mathf.Cos(windAngleRad));

    // Get sail forward direction
    Vector3 sailForward = transform.forward;

    // Dot product: 1 = parallel, 0 = perpendicular, -1 = opposite parallel
    float dot = Vector3.Dot(sailForward, windDirection);

    // Invert so perpendicular (dot=0) = max speed, parallel (dot=±1) = min speed
    // Maps to a multiplier between 0.5 (parallel) and 1.5 (perpendicular)
    float speedMultiplier = Mathf.Lerp(0.5f, 1.5f, Mathf.Abs(dot));
    shipController.SetSailAlignment(speedMultiplier);
}

    public float GetSailAngle() { return currentSailAngle; }

    public void ResetSail()
    {
        currentSailAngle = 0f;
        transform.localEulerAngles = new Vector3(
            transform.localEulerAngles.x,
            0f,
            transform.localEulerAngles.z
        );
    }
}
