using System.Collections;
using UnityEngine;

public class PlayerDeadHandler : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string deathStateName = "Dead01";
    [SerializeField] private string respawnStateName = "BaseMotion";
    [SerializeField] private float respawnDelay = 2.5f;

    [Header("Camera")]
    [SerializeField] private Transform mainCameraTransform;

    private bool _dead;
    private Quaternion _cameraOriginalLocalRot;

    private void Awake()
    {
        if (mainCameraTransform != null)
            _cameraOriginalLocalRot = mainCameraTransform.localRotation;
    }

    public void HandleDeath()
    {
        if (animator != null)
            animator.CrossFadeInFixedTime(deathStateName, 0.1f);

        if (mainCameraTransform != null)
            mainCameraTransform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        StartCoroutine(RespawnAfterDelay());
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSecondsRealtime(respawnDelay);

        CheckpointManager.Instance?.RespawnFromCheckpoint();
        ResetDeathState();
    }

    public void ResetDeathState()
    {
        if (mainCameraTransform != null)
            mainCameraTransform.localRotation = _cameraOriginalLocalRot;

        if (animator != null)
        {
            animator.enabled = true;
            animator.Rebind();
            animator.Update(0f);
            animator.speed = 1f;

            string stateName = string.IsNullOrEmpty(respawnStateName) ? "BaseMotion" : respawnStateName;
            int stateHash = Animator.StringToHash(stateName);
            if (animator.HasState(0, stateHash))
            {
                animator.Play(stateHash, 0, 0f);
                animator.Update(0f);
            }
        }

        _dead = false;
        var playerManager = GetComponent<PlayerManager>();
        if (playerManager != null)
            playerManager.SetDead(false);
    }
}
