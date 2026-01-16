using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class EnemyWakeUpCinemachineCutscene : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private CinemachineVirtualCameraBase cutsceneCamera;
    [SerializeField] private bool toggleCameraActive = true;
    [SerializeField] private Transform lookAtTarget;
    [SerializeField] private bool usePrioritySwitch = true;
    [SerializeField] private int cutscenePriority = 20;
    [SerializeField] private bool lockRotation = true;

    [Header("Offsets")]
    [SerializeField] private Vector3 cameraLocalOffset = new Vector3(0f, 1.8f, -4f);
    [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.2f, 0f);

    [Header("Timing")]
    [SerializeField] private float moveDuration = 0.8f;
    [SerializeField] private float holdDuration = 1.0f;
    [SerializeField] private AnimationCurve moveCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private bool playOnce = true;

    [Header("Animator Trigger")]
    [SerializeField] private string wakeUpStateName = "WakeUp";

    [Header("Lock While Playing")]
    [SerializeField] private bool disableStateMachine = true;
    [SerializeField] private bool disableMovement = true;
    [SerializeField] private bool disableCombat = true;

    private StateMachineSystem stateMachineSystem;
    private EnemyMovementController movementController;
    private EnemyCombatController combatController;
    private Animator animator;
    private Coroutine cutsceneRoutine;
    private bool hasPlayed;
    private int cachedPriority;
    private bool cachedPriorityValid;
    private Quaternion lockedRotation;
    private bool lockedRotationValid;

    private void Awake()
    {
        stateMachineSystem = GetComponent<StateMachineSystem>();
        movementController = GetComponent<EnemyMovementController>();
        combatController = GetComponent<EnemyCombatController>();
        animator = GetComponent<Animator>();

        if (cutsceneCamera == null)
            cutsceneCamera = GetComponent<CinemachineVirtualCameraBase>();
        if (lookAtTarget == null)
            lookAtTarget = transform;
    }

    private void Update()
    {
        if (hasPlayed && playOnce)
            return;
        if (cutsceneRoutine != null || cutsceneCamera == null || animator == null)
            return;

        if (IsInState(wakeUpStateName))
        {
            cutsceneRoutine = StartCoroutine(PlayCutscene());
        }
    }

    private bool IsInState(string stateName)
    {
        if (string.IsNullOrEmpty(stateName))
            return false;
        return animator.GetCurrentAnimatorStateInfo(0).IsName(stateName);
    }

    private IEnumerator PlayCutscene()
    {
        hasPlayed = true;
        ApplyLock();

        bool wasActive = cutsceneCamera.gameObject.activeSelf;
        if (toggleCameraActive && !wasActive)
            cutsceneCamera.gameObject.SetActive(true);
        if (usePrioritySwitch)
            ApplyPriority();

        Vector3 startPos = cutsceneCamera.transform.position;
        Quaternion startRot = cutsceneCamera.transform.rotation;
        CacheLockedRotation();

        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.0001f, moveDuration));
            float eased = moveCurve != null ? moveCurve.Evaluate(t) : t;
            UpdateCameraPose(startPos, startRot, eased);
            elapsed += Time.deltaTime;
            yield return null;
        }

        float hold = 0f;
        while (hold < holdDuration)
        {
            UpdateCameraPose(null, null, 1f);
            hold += Time.deltaTime;
            yield return null;
        }

        if (usePrioritySwitch)
            RestorePriority();
        if (toggleCameraActive && !wasActive)
            cutsceneCamera.gameObject.SetActive(false);

        ReleaseLock();
        cutsceneRoutine = null;
    }

    private void UpdateCameraPose(Vector3? startPos, Quaternion? startRot, float t)
    {
        if (lookAtTarget == null)
            return;

        Vector3 targetPos = lookAtTarget.TransformPoint(cameraLocalOffset);
        Vector3 lookAtPos = lookAtTarget.position + lookAtOffset;
        Quaternion targetRot = GetTargetRotation(lookAtPos, targetPos);

        if (startPos.HasValue && startRot.HasValue)
        {
            cutsceneCamera.transform.position = Vector3.Lerp(startPos.Value, targetPos, t);
            cutsceneCamera.transform.rotation = Quaternion.Slerp(startRot.Value, targetRot, t);
        }
        else
        {
            cutsceneCamera.transform.position = targetPos;
            cutsceneCamera.transform.rotation = targetRot;
        }
    }

    private void ApplyLock()
    {
        if (disableStateMachine && stateMachineSystem != null)
            stateMachineSystem.enabled = false;
        if (disableMovement && movementController != null)
            movementController.enabled = false;
        if (disableCombat && combatController != null)
            combatController.enabled = false;
    }

    private void ReleaseLock()
    {
        if (disableStateMachine && stateMachineSystem != null)
            stateMachineSystem.enabled = true;
        if (disableMovement && movementController != null)
            movementController.enabled = true;
        if (disableCombat && combatController != null)
            combatController.enabled = true;
    }

    private void ApplyPriority()
    {
        if (cutsceneCamera == null)
            return;
        cachedPriority = cutsceneCamera.Priority;
        cachedPriorityValid = true;
        cutsceneCamera.Priority = cutscenePriority;
    }

    private void RestorePriority()
    {
        if (cutsceneCamera == null || !cachedPriorityValid)
            return;
        cutsceneCamera.Priority = cachedPriority;
        cachedPriorityValid = false;
    }

    private void CacheLockedRotation()
    {
        if (!lockRotation)
        {
            lockedRotationValid = false;
            return;
        }

        if (lookAtTarget == null)
            return;
        Vector3 targetPos = lookAtTarget.TransformPoint(cameraLocalOffset);
        Vector3 lookAtPos = lookAtTarget.position + lookAtOffset;
        lockedRotation = Quaternion.LookRotation(lookAtPos - targetPos, Vector3.up);
        lockedRotationValid = true;
    }

    private Quaternion GetTargetRotation(Vector3 lookAtPos, Vector3 targetPos)
    {
        if (lockRotation && lockedRotationValid)
            return lockedRotation;
        return Quaternion.LookRotation(lookAtPos - targetPos, Vector3.up);
    }
}
