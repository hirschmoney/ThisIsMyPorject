using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointSystem : MonoBehaviour
{
    [Header("Checkpoints")]
    public Checkpoint[] checkpoints;

    [Header("Audio")]
    public AudioClip checkpointPingSound;
    public AudioClip finishSound;

    private int nextCheckpointIndex = 0;
    private Vector3 lastCheckpointPosition;
    private Quaternion lastCheckpointRotation;
    private AudioSource audioSource;
    private RaceHUD raceHUD;

    // Event for other scripts
    public delegate void RaceFinished(float time);
    public static event RaceFinished OnRaceFinished;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        raceHUD = FindFirstObjectByType<RaceHUD>();

        // Set total checkpoints in HUD
        if (raceHUD != null)
            raceHUD.SetTotalCheckpoints(checkpoints.Length);

        // Set initial respawn to starting position of ship
        ShipController ship = FindFirstObjectByType<ShipController>();
        if (ship != null)
        {
            lastCheckpointPosition = ship.transform.position;
            lastCheckpointRotation = ship.transform.rotation;
        }
    }

    public void CheckpointReached(int index, Vector3 position, Quaternion rotation)
    {
        // Only accept checkpoints in order
        if (index != nextCheckpointIndex) return;

        // Store respawn position
        lastCheckpointPosition = position;
        lastCheckpointRotation = rotation;

        nextCheckpointIndex++;

        // Update HUD
        if (raceHUD != null)
            raceHUD.UpdateCheckpoint(nextCheckpointIndex);

        // Check if final checkpoint
        Checkpoint cp = checkpoints[index];
        if (cp.isFinalCheckpoint)
        {
            FinishRace();
            return;
        }

        // Play checkpoint ping
        if (checkpointPingSound != null)
            audioSource.PlayOneShot(checkpointPingSound);

        Debug.Log("Checkpoint " + nextCheckpointIndex + " reached!");
    }

    void FinishRace()
    {
        if (raceHUD != null)
            raceHUD.StopTimer();

        if (finishSound != null)
            audioSource.PlayOneShot(finishSound);

        float finalTime = raceHUD != null ? raceHUD.ElapsedTime : 0f;
        OnRaceFinished?.Invoke(finalTime);

        Debug.Log("Race finished! Time: " + finalTime);
    }

    public Vector3 GetLastCheckpointPosition() { return lastCheckpointPosition; }
    public Quaternion GetLastCheckpointRotation() { return lastCheckpointRotation; }
}
