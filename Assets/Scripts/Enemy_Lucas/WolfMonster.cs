using System.Collections.Generic;
using UnityEngine;

public class WolfMonster : MonoBehaviour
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
    
    [Header("Blend Tree 配置")]
    public string speedParamName = "Speed";   // BlendTree 参数名
    public float walkBlendValue = 0.5f;       // 走路时 Speed 的值
    public float runBlendValue  = 1.0f;       // 奔跑时 Speed 的值
    public float blendDampTime  = 0.1f;       // Animator damping 时间

    [HideInInspector] public float currentBlend;  // 当前动画 Speed，用于平滑
    [HideInInspector] public float targetBlend;   // 目标动画 Speed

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
        states[StateID.Idle]      = new WolfIdleState(this);
        states[StateID.Walking]   = new WolfWalkState(this);
        states[StateID.Attacking] = new WolfFightState(this);
        states[StateID.Die]       = new WolfDieState(this);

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

public class WolfIdleState : IState
{
    private WolfMonster monster;

    public WolfIdleState(WolfMonster monster)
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

public class WolfWalkState : IState
{
    private WolfMonster monster;
    private UnityEngine.AI.NavMeshAgent agent;

    public WolfWalkState(WolfMonster monster)
    {
        this.monster = monster;
        agent = monster.GetComponent<UnityEngine.AI.NavMeshAgent>();
    }

    public void Enter()
    {
        monster.animator.SetBool("isWalk", true);

        if (agent != null)
        {
            agent.isStopped = false;
            agent.speed = 8f; // 或者后面根据 blend 再调
        }

        // 初始先用走路的 blend 值
        monster.currentBlend = monster.runBlendValue;
        monster.targetBlend  = monster.runBlendValue;
        //monster.animator.SetFloat("Speed", monster.currentBlend);
    }

    public void Execute()
    {
        if (monster.player == null || agent == null)
            return;

        // ===== 1. 先处理寻路、面向玩家 =====
        agent.SetDestination(monster.player.position);

        Vector3 lookDir = monster.player.position - monster.transform.position;
        lookDir.y = 0;
        if (lookDir.sqrMagnitude > 0.1f)
            monster.transform.rotation = Quaternion.Slerp(
                monster.transform.rotation,
                Quaternion.LookRotation(lookDir),
                5f * Time.deltaTime
            );

        if (agent.remainingDistance <= agent.stoppingDistance)
            agent.isStopped = true;
        else
            agent.isStopped = false;

        // ===== 2. 决定是“走得慢”还是“跑得快” =====
        float distance = Vector3.Distance(monster.transform.position, monster.player.position);

        // 举例：离玩家远一点 → 跑；离得近 → 比较像走
        // 你可以按自己需求调整这个 InverseLerp 的区间和方向
        float t = Mathf.InverseLerp(monster.fightDistance, monster.walkDistance, distance);
        // t: 0 附近 = fightDistance(比较近)，1 附近 = walkDistance(比较远)

        // 根据 t 在 walk 和 run 之间插值
        monster.targetBlend = Mathf.Lerp(monster.runBlendValue, monster.walkBlendValue, t);
        // 也可以反过来，视你想远处跑还是近处跑
        monster.animator.SetFloat("Speed", monster.targetBlend, 0.1f, Time.deltaTime);
        

        // （可选）让 NavMeshAgent 的 speed 也跟动画同步
        float maxMoveSpeed = 10f;   // 跑步速度
        float minMoveSpeed = 3.5f; // 慢走速度
        float moveSpeed = Mathf.Lerp(minMoveSpeed, maxMoveSpeed, Mathf.InverseLerp(
            monster.walkBlendValue,
            monster.runBlendValue,
            monster.targetBlend
        ));
        agent.speed = moveSpeed;
        
        Debug.Log("blend value"+monster.targetBlend);
        Debug.Log("move speed"+moveSpeed);
    }

    public void Exit()
    {
        if (agent != null)
            agent.isStopped = true;

        monster.animator.SetBool("isWalk", false);
        // 离开状态可以不用强行改 Speed，交给下一个状态自己设置
    }
}

public class WolfFightState : IState
{
    private WolfMonster monster;
    private UnityEngine.AI.NavMeshAgent agent;
    private HandColliderScript handColliderScript;

    public WolfFightState(WolfMonster monster)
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

public class WolfDieState : IState
{
    private WolfMonster monster;
    private UnityEngine.AI.NavMeshAgent agent;
    private Collider[] allColliders;

    public WolfDieState(WolfMonster monster)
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
         Object.Destroy(monster.gameObject, 2f);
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