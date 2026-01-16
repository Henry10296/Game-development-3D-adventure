using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    public Vector3 RespawnPosition =>
        respawnPoint != null ? respawnPoint.position : transform.position;

    public Quaternion RespawnRotation =>
        respawnPoint != null ? respawnPoint.rotation : transform.rotation;

    private void Reset()
    {
        var collider = GetComponent<Collider>();
        collider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.ReachCheckpoint(this);
    }
}
