using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    private Checkpoint checkpoint;
    private CheckpointSystem checkpointSystem;

    void Start()
    {
        checkpoint = GetComponent<Checkpoint>();
        checkpointSystem = FindFirstObjectByType<CheckpointSystem>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ship"))
        {
            checkpointSystem.CheckpointReached(
                checkpoint.checkpointIndex,
                transform.position,
                transform.rotation
            );
        }
    }
}