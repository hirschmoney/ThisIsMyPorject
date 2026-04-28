using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WindSystem : MonoBehaviour
{
    [Header("Wind Settings")]
    public float minWindInterval = 15f;
    public float maxWindInterval = 40f;
    public int numberOfDirections = 8; // N, NE, E, SE, S, SW, W, NW

    [Header("Speed Modifiers")]
    public float tailwindBonus = 5f;      // sailing with wind
    public float headwindPenalty = -3f;   // sailing against wind
    // perpendicular = no modifier

    private float currentWindAngle;
    private List<float> usedDirections = new List<float>();
    private ShipController shipController;

    // Event other scripts can listen to
    public delegate void WindChanged(float newAngle);
    public static event WindChanged OnWindChanged;

    void Start()
    {
    shipController = FindFirstObjectByType<ShipController>();
    currentWindAngle = 0f; // Start facing north
    usedDirections.Add(currentWindAngle);
    OnWindChanged?.Invoke(currentWindAngle);
    StartCoroutine(WindShiftRoutine());
    }

    IEnumerator WindShiftRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minWindInterval, maxWindInterval);
            yield return new WaitForSeconds(waitTime);

            currentWindAngle = GetNewWindDirection();
            usedDirections.Add(currentWindAngle);
            OnWindChanged?.Invoke(currentWindAngle);

            Debug.Log("Wind shifted to: " + currentWindAngle + " degrees");
        }
    }

    float GetNewWindDirection()
    {
        float newAngle;
        int maxAttempts = 100;
        int attempts = 0;

        do
        {
            newAngle = Mathf.Round(Random.Range(0f, 360f));
            attempts++;
        }
        // Keep trying until we get an angle that is at least 30 degrees away from all used directions
        while (IsAngleTooClose(newAngle) && attempts < maxAttempts);

        return newAngle;
    }

    bool IsAngleTooClose(float angle)
    {
        foreach (float used in usedDirections)
        {
            if (Mathf.Abs(Mathf.DeltaAngle(angle, used)) < 30f)
                return true;
        }
        return false;
    }

    public float GetWindSpeedModifier(float shipAngle)
    {
        // Get angle difference between ship heading and wind direction
        float angleDiff = Mathf.DeltaAngle(shipAngle, currentWindAngle);
        float absAngle = Mathf.Abs(angleDiff);

        if (absAngle <= 45f)
        {
            // Sailing with wind - tailwind bonus
            float t = 1f - (absAngle / 45f);
            return Mathf.Lerp(0f, tailwindBonus, t);
        }
        else if (absAngle >= 135f)
        {
            // Sailing against wind - headwind penalty
            float t = (absAngle - 135f) / 45f;
            return Mathf.Lerp(0f, headwindPenalty, t);
        }
        else
        {
            // Perpendicular - no modifier
            return 0f;
        }
    }

    public float GetCurrentWindAngle() { return currentWindAngle; }
}
