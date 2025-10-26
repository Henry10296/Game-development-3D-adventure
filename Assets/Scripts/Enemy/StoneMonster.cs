using UnityEngine;

// 通用状态接口
public interface IEnemyState
{
    void Enter();
    void Update();
    void Exit();
}

// ==========================
// 🪨 StoneMonster 主体脚本
// ==========================
public class StoneMonster : MonoBehaviour
{
    [Header("状态切换距离")]
    public float walkDistance = 10f;      // 玩家靠近到该距离进入 Walk 状态
    public float fightDistance = 3f;      // 玩家靠近到该距离进入 Fight 状态

    [Header("引用对象")]
    public Transform player;              // 玩家位置
    public Animator animator;             // 动画控制器

    private StateMachine stateMachine;

    private void Start()
    {
        stateMachine = new StateMachine();
    }

    private void Update()
    {
        stateMachine.Update();

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= fightDistance)
        {
            stateMachine.ChangeState("Fight");
        }
        else if (distance <= walkDistance)
        {
            stateMachine.ChangeState("Walk");
        }
        else
        {
            stateMachine.ChangeState("Idle");
        }
    }

    public void PlayAnimation(string animName)
    {
        if (animator != null)
        {
            animator.Play(animName);
        }
    }
}

// ==========================
// 🪨 Idle 状态
// ==========================
public class StoneIdleState : IEnemyState
{
    private StoneMonster monster;

    public StoneIdleState(StoneMonster monster)
    {
        this.monster = monster;
    }

    public void Enter()
    {
        monster.PlayAnimation("Idle");
    }

    public void Update()
    {
        // Idle 状态下可加入轻微抖动或待机动作
    }

    public void Exit()
    {
        // 离开 Idle 状态时可添加清理逻辑
    }
}

// ==========================
// 🚶 Walk 状态
// ==========================
public class StoneWalkState : IEnemyState
{
    private StoneMonster monster;
    private float speed = 2f;

    public StoneWalkState(StoneMonster monster)
    {
        this.monster = monster;
    }

    public void Enter()
    {
        monster.PlayAnimation("Walk");
    }

    public void Update()
    {
        if (monster.player == null) return;

        Vector3 dir = (monster.player.position - monster.transform.position).normalized;
        monster.transform.position += dir * speed * Time.deltaTime;
        monster.transform.LookAt(monster.player);
    }

    public void Exit()
    {
        // 离开 Walk 状态
    }
}

// ==========================
// ⚔️ Fight 状态
// ==========================
public class StoneFightState : IEnemyState
{
    private StoneMonster monster;
    private float attackCooldown = 2f;
    private float timer;

    public StoneFightState(StoneMonster monster)
    {
        this.monster = monster;
    }

    public void Enter()
    {
        monster.PlayAnimation("Fight");
        timer = 0f;
    }

    public void Update()
    {
        timer += Time.deltaTime;
        if (timer >= attackCooldown)
        {
            monster.PlayAnimation("Fight"); // 播放攻击动画
            timer = 0f;
        }

        monster.transform.LookAt(monster.player);
    }

    public void Exit()
    {
        // 离开 Fight 状态
    }
}