using UnityEngine;

public class AnimatorRootMotionProxy : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void OnAnimatorMove()
    {
        if (animator != null)
        {
            animator.ApplyBuiltinRootMotion();
        }
    }
}
