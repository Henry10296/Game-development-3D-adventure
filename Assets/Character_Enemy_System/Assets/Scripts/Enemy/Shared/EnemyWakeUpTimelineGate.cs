using UnityEngine;
using UnityEngine.Playables;

public class EnemyWakeUpTimelineGate : MonoBehaviour
{
    [Header("Timeline")]
    [SerializeField] private PlayableDirector playableDirector;
    [SerializeField] private bool playOnce = true;

    [Header("Animator State Names")]
    [SerializeField] private string wakeUpStateName = "WakeUp";

    [Header("Lock While Playing")]
    [SerializeField] private bool disableStateMachine = true;
    [SerializeField] private bool disableMovement = true;
    [SerializeField] private bool disableCombat = true;

    private StateMachineSystem stateMachineSystem;
    private EnemyMovementController movementController;
    private EnemyCombatController combatController;
    private Animator animator;
    private bool hasPlayed;

    private void Awake()
    {
        stateMachineSystem = GetComponent<StateMachineSystem>();
        movementController = GetComponent<EnemyMovementController>();
        combatController = GetComponent<EnemyCombatController>();
        animator = GetComponent<Animator>();

        if (playableDirector == null)
            playableDirector = GetComponent<PlayableDirector>();
    }

    private void OnEnable()
    {
        if (playableDirector != null)
            playableDirector.stopped += OnTimelineStopped;
    }

    private void OnDisable()
    {
        if (playableDirector != null)
            playableDirector.stopped -= OnTimelineStopped;
    }

    private void Update()
    {
        if (hasPlayed && playOnce)
            return;
        if (playableDirector == null || animator == null)
            return;

        if (IsInState(wakeUpStateName))
        {
            hasPlayed = true;
            ApplyLock();
            playableDirector.Play();
        }
    }

    private bool IsInState(string stateName)
    {
        if (string.IsNullOrEmpty(stateName))
            return false;
        return animator.GetCurrentAnimatorStateInfo(0).IsName(stateName);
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

    private void OnTimelineStopped(PlayableDirector director)
    {
        ReleaseLock();
    }
}
