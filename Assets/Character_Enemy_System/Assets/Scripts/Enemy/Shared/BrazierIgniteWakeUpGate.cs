using System.Collections.Generic;
using UnityEngine;

public class BrazierIgniteWakeUpGate : MonoBehaviour
{
    [Header("Brazier Requirement")]
    [SerializeField] private int requiredCount = 3;
    [SerializeField] private List<BrazierIgnitePickup> braziers = new List<BrazierIgnitePickup>();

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
    private int ignitedCount;
    private bool unlocked;

    private void Awake()
    {
        stateMachineSystem = GetComponent<StateMachineSystem>();
        movementController = GetComponent<EnemyMovementController>();
        combatController = GetComponent<EnemyCombatController>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        BrazierIgnitePickup.OnBrazierIgnited += HandleIgnited;
    }

    private void OnDisable()
    {
        BrazierIgnitePickup.OnBrazierIgnited -= HandleIgnited;
    }

    private void Start()
    {
        ignitedCount = CountAlreadyIgnited();
        if (ignitedCount >= requiredCount)
        {
            unlocked = true;
            return;
        }

        ApplyLockedState();
    }

    private void HandleIgnited(BrazierIgnitePickup brazier)
    {
        if (unlocked || brazier == null)
            return;

        if (braziers.Count > 0 && !braziers.Contains(brazier))
            return;

        ignitedCount++;
        if (ignitedCount >= requiredCount)
        {
            unlocked = true;
            ReleaseLockedState();
        }
    }

    private int CountAlreadyIgnited()
    {
        if (braziers.Count == 0)
            return 0;

        int count = 0;
        for (int i = 0; i < braziers.Count; i++)
        {
            if (braziers[i] != null && braziers[i].HasIgnited)
                count++;
        }
        return count;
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
