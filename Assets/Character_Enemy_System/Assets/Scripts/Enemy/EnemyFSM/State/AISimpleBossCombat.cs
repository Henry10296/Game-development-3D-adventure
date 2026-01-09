using UnityEngine;

[CreateAssetMenu(fileName = "AISimpleBossCombat", menuName = "StateMachine/State/AISimpleBossCombat")]
public class AISimpleBossCombat : StateActionSO
{
    [Header("Distances")]
    [SerializeField] private float attackDistance = 2f;
    [SerializeField] private float runDistance = 8f;

    [Header("Animation")]
    [SerializeField] private string normalAttackState = "Spider_Attack_1";

    private BossHealthAndEndurance bossHealthAndEndurance;

    private readonly int verticalHash = Animator.StringToHash("Vertical");
    private readonly int horizontalHash = Animator.StringToHash("Horizontal");
    private readonly int moveSpeedHash = Animator.StringToHash("MoveSpeed");

    public override void OnEnter(StateMachineSystem stateMachineSystem)
    {
        base.OnEnter(stateMachineSystem);
        bossHealthAndEndurance = stateMachineSystem.GetComponent<BossHealthAndEndurance>();
        if (bossHealthAndEndurance != null)
        {
            bossHealthAndEndurance.AppearBar();
        }
    }

    public override void OnUpdate()
    {
        Transform target = enemyCombatController != null ? enemyCombatController.GetCurrentTarget() : null;
        if (target == null)
        {
            SetMoveParams(0f, 0f, 0f);
            return;
        }

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        float distance = toTarget.magnitude;
        if (distance <= attackDistance)
        {
            SetMoveParams(0f, 0f, 0f);
            MoveTowards(Vector3.zero, 0f);
            TryPlayAttack();
        }
        else
        {
            float moveSpeed = distance > runDistance ? enemyParameter.runSpeed : enemyParameter.walkSpeed;
            SetMoveParams(1f, 0f, moveSpeed);
            MoveTowards(toTarget.normalized, moveSpeed);
        }

        LookAtTarget(target);
    }

    private void SetMoveParams(float vertical, float horizontal, float moveSpeed)
    {
        if (animator == null)
        {
            return;
        }

        animator.SetFloat(verticalHash, vertical, 0.1f, Time.deltaTime);
        animator.SetFloat(horizontalHash, horizontal, 0.1f, Time.deltaTime);
        animator.SetFloat(moveSpeedHash, moveSpeed, 0.1f, Time.deltaTime);
    }

    private void TryPlayAttack()
    {
        if (animator == null)
        {
            return;
        }

        if (animator.IsInTransition(0))
        {
            return;
        }

        if (animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
        {
            return;
        }

        animator.Play(normalAttackState);
    }

    private void MoveTowards(Vector3 direction, float moveSpeed)
    {
        if (enemyMovementController == null)
        {
            return;
        }

        enemyMovementController.CharacterMoveInterface(direction, moveSpeed, true);
    }

    private void LookAtTarget(Transform target)
    {
        if (target == null)
        {
            return;
        }

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude <= 0.001f)
        {
            return;
        }

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.LookRotation(dir.normalized),
            Time.deltaTime * enemyParameter.rotationSpeed);
    }
}
