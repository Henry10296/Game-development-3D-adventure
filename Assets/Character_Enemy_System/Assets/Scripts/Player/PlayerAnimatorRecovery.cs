using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimatorRecovery : MonoBehaviour
{
    [SerializeField] private KeyCode resetKey = KeyCode.Y;
    [SerializeField] private Animator animator;
    [SerializeField] private ThirdPersonController thirdPersonController;
    [SerializeField] private bool resetAllAnimators = true;
    [SerializeField] private Animator[] extraAnimators;
    [SerializeField] private bool rebindAnimator = false;
    [SerializeField] private bool clearLockOn = true;
    [SerializeField] private bool clearExtraAct = true;
    [SerializeField] private bool setReleasedOnReset = true;
    [SerializeField] private bool setAnimSpeedToOne = true;

    private readonly List<Animator> cachedAnimators = new List<Animator>();

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        if (thirdPersonController == null)
            thirdPersonController = GetComponent<ThirdPersonController>();
        CacheAnimators();
    }

    private void Update()
    {
        if (Input.GetKeyDown(resetKey))
            ResetAnimatorState();
    }

    public void ResetAnimatorState()
    {
        CacheAnimators();

        foreach (var targetAnimator in cachedAnimators)
        {
            ResetAnimatorParameters(targetAnimator);
        }

        if (thirdPersonController != null)
            thirdPersonController.ForceResetToIdle();

        var parkourController = GetComponent<Climbing.ThirdPersonController>();
        if (parkourController != null)
            parkourController.ForceResetToIdle();
    }

    private void CacheAnimators()
    {
        cachedAnimators.Clear();
        if (resetAllAnimators)
        {
            foreach (var found in GetComponentsInChildren<Animator>(true))
            {
                if (found != null && !cachedAnimators.Contains(found))
                    cachedAnimators.Add(found);
            }
        }

        if (animator != null && !cachedAnimators.Contains(animator))
            cachedAnimators.Add(animator);

        if (extraAnimators == null)
            return;

        foreach (var extra in extraAnimators)
        {
            if (extra != null && !cachedAnimators.Contains(extra))
                cachedAnimators.Add(extra);
        }
    }

    private void ResetAnimatorParameters(Animator targetAnimator)
    {
        if (targetAnimator == null)
            return;

        if (rebindAnimator)
        {
            targetAnimator.Rebind();
            targetAnimator.Update(0f);
        }

        bool hasAnimSpeed = false;
        bool hasReleased = false;
        int animSpeedHash = Animator.StringToHash("AnimSpeed");
        int releasedHash = Animator.StringToHash("Released");
        int lockOnHash = Animator.StringToHash("LockOn");
        int extraActHash = Animator.StringToHash("ExtraAct");

        foreach (var param in targetAnimator.parameters)
        {
            if (!clearLockOn && param.nameHash == lockOnHash)
                continue;
            if (!clearExtraAct && param.nameHash == extraActHash)
                continue;

            switch (param.type)
            {
                case AnimatorControllerParameterType.Float:
                    targetAnimator.SetFloat(param.nameHash, 0f);
                    break;
                case AnimatorControllerParameterType.Int:
                    targetAnimator.SetInteger(param.nameHash, 0);
                    break;
                case AnimatorControllerParameterType.Bool:
                    targetAnimator.SetBool(param.nameHash, false);
                    break;
                case AnimatorControllerParameterType.Trigger:
                    targetAnimator.ResetTrigger(param.nameHash);
                    break;
            }

            if (param.nameHash == animSpeedHash)
                hasAnimSpeed = true;
            if (param.nameHash == releasedHash)
                hasReleased = true;
        }

        targetAnimator.speed = 1f;

        if (setAnimSpeedToOne && hasAnimSpeed)
            targetAnimator.SetFloat(animSpeedHash, 1f);
        if (setReleasedOnReset && hasReleased)
            targetAnimator.SetBool(releasedHash, true);
    }
}
