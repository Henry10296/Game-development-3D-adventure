using UnityEngine;

[CreateAssetMenu(fileName = "StoneBossCombat", menuName = "StateMachine/State/StoneBossCombat")]
public class StoneBossCombat : StateActionSO
{
    // UI for boss only.
    private BossHealthAndEndurance bossHealthAndEndurance;

    [Header("Distances")]
    [SerializeField] private float backwardDistance = 2f;
    [SerializeField] private float attackDistance = 3f;
    [SerializeField] private float chaseDistance = 6f;
    [SerializeField] private float runDistance = 10f;

    [Header("Normal Attacks")]
    [SerializeField] private string attackStatePrefix = "NormalAttack.";
    [SerializeField] private string[] normalAttackNames = { "Attack1", "Attack2", "Attack3" };

    [Header("Abilities")]
    [SerializeField] private bool enableAbilities = true;
    [System.NonSerialized] private CombatAbilityBase currentAbility;

    private int verticalHash = Animator.StringToHash("Vertical");
    private int horizontalHash = Animator.StringToHash("Horizontal");
    private int moveSpeedHash = Animator.StringToHash("MoveSpeed");

    private int randomHorizontal;

    protected override void Init(StateMachineSystem stateMachineSystem)
    {
        base.Init(stateMachineSystem);
        bossHealthAndEndurance = stateMachineSystem.GetComponent<BossHealthAndEndurance>();
    }

    public override void OnEnter(StateMachineSystem stateMachineSystem)
    {
        base.OnEnter(stateMachineSystem);
        currentAbility = null;
        animator.Play("WakeUp");
        if (bossHealthAndEndurance != null)
        {
            bossHealthAndEndurance.AppearBar();
        }
    }

    public override void OnUpdate()
    {
        if (!TryUseAbility())
        {
            NormalCombatMove();
        }
        LookAtTarget();
    }

    private bool TryUseAbility()
    {
        if (!enableAbilities)
            return false;

        if (currentAbility == null)
        {
            currentAbility = enemyCombatController.GetRandomAvailableAbility();
        }

        if (currentAbility == null)
            return false;

        currentAbility.InvokeAbility();

        if (currentAbility.GetAbilityAvailable() == false)
        {
            currentAbility = null;
        }

        return true;
    }

    private void NormalCombatMove()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsTag("Roll") ||
            animator.GetCurrentAnimatorStateInfo(0).IsTag("Ability") ||
            animator.IsInTransition(0) ||
            animator.GetCurrentAnimatorStateInfo(0).IsTag("GSAbililty"))
        {
            return;
        }

        if (animator.GetCurrentAnimatorStateInfo(0).IsTag("Motion") &&
            !Mathf.Approximately(enemyCombatController.GetCurrentTargetDistance(), -1f))
        {
            float distance = enemyCombatController.GetCurrentTargetDistance();

            if (distance < attackDistance)
            {
                if (!animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack") &&
                    !animator.GetCurrentAnimatorStateInfo(0).IsTag("Ability") &&
                    !animator.GetCurrentAnimatorStateInfo(0).IsTag("GSAbililty") &&
                    !animator.IsInTransition(0))
                {
                    animator.Play(GetRandomNormalAttack());
                }
            }
            else if (distance < backwardDistance)
            {
                animator.SetFloat(verticalHash, -1f, 0.1f, Time.deltaTime);
                animator.SetFloat(horizontalHash, 0f, 0.1f, Time.deltaTime);
                animator.SetFloat(moveSpeedHash, enemyParameter.walkSpeed, 0.1f, Time.deltaTime);
                randomHorizontal = GetRandomHorizontal();
            }
            else if (distance > backwardDistance && distance < chaseDistance)
            {
                animator.SetFloat(verticalHash, 0f, 0.1f, Time.deltaTime);
                animator.SetFloat(horizontalHash, randomHorizontal, 0.1f, Time.deltaTime);
                animator.SetFloat(moveSpeedHash, enemyParameter.walkSpeed, 0.1f, Time.deltaTime);
            }
            else if (distance > chaseDistance && distance < runDistance)
            {
                animator.SetFloat(verticalHash, 1f, 0.1f, Time.deltaTime);
                animator.SetFloat(horizontalHash, 0f, 0.1f, Time.deltaTime);
                animator.SetFloat(moveSpeedHash, enemyParameter.walkSpeed, 0.1f, Time.deltaTime);
                randomHorizontal = GetRandomHorizontal();
            }
            else if (distance > runDistance)
            {
                animator.SetFloat(verticalHash, 1f, 0.1f, Time.deltaTime);
                animator.SetFloat(horizontalHash, 0f, 0.1f, Time.deltaTime);
                animator.SetFloat(moveSpeedHash, enemyParameter.runSpeed, 0.1f, Time.deltaTime);
            }
        }
        else
        {
            animator.SetFloat(verticalHash, 0f, 0.1f, Time.deltaTime);
            animator.SetFloat(horizontalHash, 0f, 0.1f, Time.deltaTime);
            animator.SetFloat(moveSpeedHash, 0f, 0.1f, Time.deltaTime);
        }
    }

    private void LookAtTarget()
    {
        Transform target = enemyCombatController.GetCurrentTarget();
        if (!target)
            return;
        transform.forward = Vector3.Lerp(transform.forward,
            target.transform.position - transform.position,
            Time.deltaTime * enemyParameter.rotationSpeed);
    }

    private string GetRandomNormalAttack()
    {
        if (normalAttackNames == null || normalAttackNames.Length == 0)
            return attackStatePrefix + "Attack1";
        int index = Random.Range(0, normalAttackNames.Length);
        return attackStatePrefix + normalAttackNames[index];
    }

    private int GetRandomHorizontal()
    {
        int randomNum = Random.Range(0, 100);
        return randomNum > 50 ? 1 : -1;
    }
}
