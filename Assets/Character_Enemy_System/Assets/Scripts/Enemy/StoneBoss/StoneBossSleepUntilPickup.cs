using UnityEngine;

public class StoneBossSleepUntilPickup : MonoBehaviour
{
    [Header("Pickup Gate")]
    [SerializeField] private InvertedBronzeJarPickup pickupSource;

    [Header("Behavior")]
    [SerializeField] private bool disableStateMachine = true;
    [SerializeField] private bool disableMovement = true;
    [SerializeField] private bool disableCombat = true;
    [SerializeField] private bool playSleepOnLock = true;
    [SerializeField] private bool playWakeUpOnUnlock = true;
    [SerializeField] private string sleepStateName = "Sleep";
    [SerializeField] private string wakeUpStateName = "WakeUp";

    private StateMachineSystem stateMachineSystem;
    private EnemyMovementController movementController;
    private EnemyCombatController combatController;
    private Animator animator;
    private bool unlocked;

    private void Awake()
    {
        stateMachineSystem = GetComponent<StateMachineSystem>();
        movementController = GetComponent<EnemyMovementController>();
        combatController = GetComponent<EnemyCombatController>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (IsLocked())
        {
            ApplyLockedState();
        }
        else
        {
            unlocked = true;
        }
    }

    private void Update()
    {
        if (unlocked)
            return;

        if (!IsLocked())
        {
            unlocked = true;
            ReleaseLockedState();
        }
    }

    private bool IsLocked()
    {
        return pickupSource != null;
    }

    private void ApplyLockedState()
    {
        if (disableStateMachine && stateMachineSystem != null)
            stateMachineSystem.enabled = false;
        if (disableMovement && movementController != null)
            movementController.enabled = false;
        if (disableCombat && combatController != null)
            combatController.enabled = false;

        if (playSleepOnLock && animator != null && !string.IsNullOrEmpty(sleepStateName))
        {
            animator.Play(sleepStateName);
        }
    }

    private void ReleaseLockedState()
    {
        if (disableStateMachine && stateMachineSystem != null)
            stateMachineSystem.enabled = true;
        if (disableMovement && movementController != null)
            movementController.enabled = true;
        if (disableCombat && combatController != null)
            combatController.enabled = true;

        if (playWakeUpOnUnlock && animator != null && !string.IsNullOrEmpty(wakeUpStateName))
        {
            animator.Play(wakeUpStateName);
        }
    }
}
