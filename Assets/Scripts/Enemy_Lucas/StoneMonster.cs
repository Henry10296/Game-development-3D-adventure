using System.Collections.Generic;
using UnityEngine;

public class StoneMonster : MonoBehaviour
{
    [Header("感应范围设置")]
    public float walkDistance = 20f;
    public float fightDistance = 5f;

    [Header("引用")]
    public Transform player;
    public Animator animator;

    private StateMachine stateMachine;
    private Dictionary<StateID, IState> states = new Dictionary<StateID, IState>();

    // ★ 新增：生命与死亡标记
    private EnemyHealth health;
    private bool isDead = false;

    private void Start()
    {
        stateMachine = new StateMachine();

        // ★ 获取 EnemyHealth 并订阅死亡事件
        health = GetComponent<EnemyHealth>();
        if (health == null)
        {
            Debug.LogError("[StoneMonster] 缺少 EnemyHealth 组件！");
        }
        else
        {
            health.OnDied += HandleDied;
        }

        // 初始化各状态
        states[StateID.Idle]      = new StoneIdleState(this);
        states[StateID.Walking]   = new StoneWalkState(this);
        states[StateID.Attacking] = new StoneFightState(this);
        states[StateID.Die]       = new StoneDieState(this);

        // 注册状态到状态机（★ 补上 Die 的注册）
        stateMachine.AddState(StateID.Idle,      states[StateID.Idle]);
        stateMachine.AddState(StateID.Walking,   states[StateID.Walking]);
        stateMachine.AddState(StateID.Attacking, states[StateID.Attacking]);
        stateMachine.AddState(StateID.Die,       states[StateID.Die]);  // ★

        // 设置初始状态
        stateMachine.ChangeState(states[StateID.Idle]);
    }

    private void OnDestroy()
    {
        if (health != null) health.OnDied -= HandleDied;
    }

    private void Update()
    {
        // ★ 死亡后不再进行距离状态切换，只让当前死亡状态运行
        if (isDead)
        {
            stateMachine.Update();
            return;
        }

        stateMachine.Update();

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= fightDistance)
            stateMachine.ChangeState(states[StateID.Attacking]);
        else if (distance <= walkDistance)
            stateMachine.ChangeState(states[StateID.Walking]);
        else
            stateMachine.ChangeState(states[StateID.Idle]);
    }

    // ★ 收到死亡事件 → 切换到 Die
    private void HandleDied()
    {
        if (isDead) return;
        isDead = true;
        stateMachine.ChangeState(states[StateID.Die]);
    }
}
#region ==== 各个状态实现 ====

/// <summary>
/// Idle 状态
/// </summary>
public class StoneIdleState : IState
{
    private StoneMonster monster;

    public StoneIdleState(StoneMonster monster)
    {
        this.monster = monster;
    }

    public void Enter()
    {
        monster.animator.SetBool("isIdle", true);
    }

    public void Execute()
    {
        // Idle 状态下不执行移动逻辑
    }

    public void Exit()
    {
        monster.animator.SetBool("isIdle", false);
    }
}

/// <summary>
/// Walk 状态
/// </summary>
public class StoneWalkState : IState
{
    private StoneMonster monster;
    private UnityEngine.AI.NavMeshAgent agent;

    public StoneWalkState(StoneMonster monster)
    {
        this.monster = monster;
        agent = monster.GetComponent<UnityEngine.AI.NavMeshAgent>(); // 获取 NavMeshAgent
    }

    public void Enter()
    {
        // 设置动画状态
        monster.animator.SetBool("isWalk", true);

        if (agent != null)
        {
            agent.isStopped = false;
            agent.speed = 8f; // 你可以根据怪物类型自定义
        }
    }

    public void Execute()
    {
        if (monster.player == null || agent == null)
            return;

        // 设置目标位置为玩家当前位置
        agent.SetDestination(monster.player.position);

        // 保持朝向玩家方向（若需要）
        Vector3 lookDir = monster.player.position - monster.transform.position;
        lookDir.y = 0; // 避免垂直旋转
        if (lookDir.sqrMagnitude > 0.1f)
            monster.transform.rotation = Quaternion.Slerp(monster.transform.rotation, Quaternion.LookRotation(lookDir), 5f * Time.deltaTime);

        // 如果距离足够近就停止移动
        if (agent.remainingDistance <= agent.stoppingDistance)
            agent.isStopped = true;
        else
            agent.isStopped = false;
    }

    public void Exit()
    {
        if (agent != null)
            agent.isStopped = true;

        monster.animator.SetBool("isWalk", false);
    }
}

/// <summary>
/// Fight 状态
/// </summary>
public class StoneFightState : IState
{
    private StoneMonster monster;
    private UnityEngine.AI.NavMeshAgent agent;
    private HandColliderScript handColliderScript;

    public StoneFightState(StoneMonster monster)
    {
        this.monster = monster;
        agent = monster.GetComponent<UnityEngine.AI.NavMeshAgent>();
    }

    public void Enter()
    {
        monster.animator.SetBool("isFight", true);
        agent.SetDestination(monster.transform.position);

        // 获取 HandCollider 物体上的 Collider
        Collider[] colliders = monster.GetComponentsInChildren<Collider>();
        
        foreach (var collider in colliders)
        {
            if (collider.gameObject.name == "HandCollider") // 判断是否是目标物体
            {
                // 获取 HandColliderScript 组件
                handColliderScript = collider.GetComponent<HandColliderScript>();
                if (handColliderScript != null)
                {
                    handColliderScript.EnableDamageDetection(true); // 开启伤害检测
                }
                else
                {
                    Debug.LogError("HandCollider 上未找到 HandColliderScript 脚本！");
                }
                break; // 找到之后退出循环
            }
        }

        if (handColliderScript == null)
        {
            Debug.LogError("未找到 HandCollider 或 HandColliderScript 脚本！");
        }
    }

    public void Execute()
    {
        if (monster.player == null) return;

        Vector3 lookDir = monster.player.position - monster.transform.position;
        lookDir.y = 0; // 避免垂直旋转
        if (lookDir.sqrMagnitude > 0.1f)
            monster.transform.rotation = Quaternion.Slerp(monster.transform.rotation, Quaternion.LookRotation(lookDir), 5f * Time.deltaTime);
    }

    public void Exit()
    {
        if (handColliderScript != null)
        {
            handColliderScript.EnableDamageDetection(false); // 退出战斗时禁用伤害检测
        }
        monster.animator.SetBool("isFight", false);
    }
}

public class StoneDieState : IState
{
    private StoneMonster monster;
    private UnityEngine.AI.NavMeshAgent agent;
    private Collider[] allColliders;

    public StoneDieState(StoneMonster monster)
    {
        this.monster = monster;
        agent = monster.GetComponent<UnityEngine.AI.NavMeshAgent>();
        allColliders = monster.GetComponentsInChildren<Collider>(includeInactive: true);
    }

    public void Enter()
    {
        // 停止寻路
        if (agent != null)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        // 关闭所有碰撞，避免继续打/被打
        foreach (var c in allColliders)
        {
            c.enabled = false;
        }

        // 播放死亡动画（你也可以改用触发器：SetTrigger("Die")）
        monster.animator.SetBool("isIdle",  false);
        monster.animator.SetBool("isWalk",  false);
        monster.animator.SetBool("isFight", false);
        monster.animator.SetTrigger("isDie");

        // 可选：几秒后销毁尸体
         Object.Destroy(monster.gameObject, 5f);
    }

    public void Execute()
    {
        // 死亡状态通常无需执行逻辑；可等待动画事件回调做掉落/销毁
    }

    public void Exit()
    {
        // 一般不会离开死亡状态
    }
}



#endregion