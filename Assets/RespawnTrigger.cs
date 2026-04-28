using UnityEngine;

public class RespawnTrigger : MonoBehaviour
{
    private RespawnSystem respawnSystem;

    void Start()
    {
        respawnSystem = FindFirstObjectByType<RespawnSystem>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ship"))
            respawnSystem.TriggerRespawn();
    }
}
