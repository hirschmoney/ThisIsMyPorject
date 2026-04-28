using UnityEngine;
using UnityEngine.InputSystem;

public class ShipController : MonoBehaviour
{
    [Header("Steering (Player 1)")]
    public float turnSpeed = 80f;

    [Header("Sails (Player 2)")]
    public float sailAdjustSpeed = 60f;
    public float maxSailAngle = 90f;

    [Header("Movement")]
    public float maxSpeed = 10f;
    public float accelerationRate = 2f;
    public float decelerationRate = 1.5f;

    [Header("Sail Visuals")]
    public GameObject sailObject;

    [Header("Turning Inertia")]
    public float turnAcceleration = 120f;
    public float turnDeceleration = 180f;
    public float maxTurnSpeed = 80f;

    private float currentTurnSpeed = 0f;

    private Rigidbody rb;
    private float currentSailAngle = 0f;
    private float currentSpeed = 0f;

    private float sailAlignment = 0f;

    public void SetSailAlignment(float alignment)
{
    sailAlignment = alignment;
}

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY
                       | RigidbodyConstraints.FreezeRotationX
                       | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        HandleSteering();
        HandleSails();
        UpdateSailVisuals();
    }

    void FixedUpdate()
    {
        MoveShip();
    }

    void HandleSteering()
{
    float steerInput = 0f;
    if (Keyboard.current.aKey.isPressed) steerInput = -1f;
    if (Keyboard.current.dKey.isPressed) steerInput = 1f;

    if (steerInput != 0f)
    {
        // Gradually accelerate toward max turn speed in the input direction
        currentTurnSpeed = Mathf.MoveTowards(
            currentTurnSpeed,
            maxTurnSpeed * steerInput,
            turnAcceleration * Time.deltaTime
        );
    }
    else
    {
        // Gradually decelerate back to zero when no input
        currentTurnSpeed = Mathf.MoveTowards(
            currentTurnSpeed,
            0f,
            turnDeceleration * Time.deltaTime
        );
    }

    transform.Rotate(0f, currentTurnSpeed * Time.deltaTime, 0f);
}

  void HandleSails()
{
    // Base speed driven by sailAlignment set by SailController
    float targetSpeed = maxSpeed * sailAlignment;

    WindSystem wind = FindFirstObjectByType<WindSystem>();
    float windModifier = wind != null ? wind.GetWindSpeedModifier(transform.eulerAngles.y) : 0f;
    targetSpeed = Mathf.Max(0f, targetSpeed + windModifier);

    if (currentSpeed < targetSpeed)
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accelerationRate * Time.deltaTime);
    else
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, decelerationRate * Time.deltaTime);
}

    void MoveShip()
{
    Vector3 forwardDirection = transform.forward;
    float alignedSpeed = currentSpeed * sailAlignment;
    rb.linearVelocity = forwardDirection * alignedSpeed;
}

    void UpdateSailVisuals()
    {
        if (sailObject == null) return;

        float sailOpenAmount = Mathf.Abs(currentSailAngle) / maxSailAngle;
        Vector3 scale = sailObject.transform.localScale;
        scale.x = Mathf.Lerp(0.1f, 1f, sailOpenAmount);
        sailObject.transform.localScale = scale;
    }

    public float GetCurrentSailAngle() { return currentSailAngle; }
    public float GetCurrentSpeed() { return currentSpeed; }
    public void ResetInputs()
    {
        currentSailAngle = 0f;
        currentSpeed = 0f;
    }
}
