using System.Collections;
using System.Collections.Generic;
using Test_script;
using UnityEngine;
using UnityEngine.AI;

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

    private EnemyHealth health;
    private NavMeshAgent agent; // 缓存 Agent 引用

    // 状态标记
    private bool isDead = false;
    private bool isFrozen = false; // ★ 新增：定身开关
    private Coroutine freezeCoroutine; // 记录当前的定身协程

    [Header("攻击窗口")]
    public float attackInterval = 1.2f;
    public float attackDamageWindow = 0.2f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        stateMachine = new StateMachine();

        health = GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.OnDied += HandleDied;
        }

        // 初始化状态
        states[StateID.Idle]      = new StoneIdleState(this);
        states[StateID.Walking]   = new StoneWalkState(this);
        states[StateID.Attacking] = new StoneFightState(this);
        states[StateID.Die]       = new StoneDieState(this);

        stateMachine.AddState(StateID.Idle,      states[StateID.Idle]);
        stateMachine.AddState(StateID.Walking,   states[StateID.Walking]);
        stateMachine.AddState(StateID.Attacking, states[StateID.Attacking]);
        stateMachine.AddState(StateID.Die,       states[StateID.Die]);

        stateMachine.ChangeState(states[StateID.Idle]);
    }

    private void OnDestroy()
    {
        if (health != null) health.OnDied -= HandleDied;
    }

    // ★★★ 外部调用的定身接口 ★★★
    public void Freeze(float duration)
    {
        if (isDead) return; // 死了就不能被定身了

        // 如果已经在定身，先停止旧的，重新计时
        if (freezeCoroutine != null) StopCoroutine(freezeCoroutine);
        freezeCoroutine = StartCoroutine(FreezeRoutine(duration));
    }

    // ★★★ 绝对定身逻辑 ★★★
    IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;

        // 1. 物理层刹车
        if (agent != null && agent.isOnNavMesh)
        {
            agent.velocity = Vector3.zero;     // 动能归零
            agent.isStopped = true;            // 逻辑停止
            agent.updatePosition = false;      // 禁止修改位移
            agent.updateRotation = false;      // 禁止修改旋转
            agent.ResetPath();                 // 清空路径
        }

        // 2. 视觉层刹车 (暂停动画)
        float originalAnimSpeed = 1f;
        if (animator != null)
        {
            originalAnimSpeed = animator.speed;
            animator.speed = 0f; // 动画暂停
        }

        // 等待定身时间
        yield return new WaitForSeconds(duration);

        // 3. 恢复
        if (!isDead)
        {
            isFrozen = false; // 解锁 Update

            // 恢复动画
            if (animator != null) animator.speed = originalAnimSpeed;

            // 恢复 Agent
            if (agent != null && agent.isOnNavMesh)
            {
                agent.updatePosition = true;
                agent.updateRotation = true;
                agent.isStopped = false; 
                // 此时状态机会在下一帧接管，根据距离重新 SetDestination
            }
        }
    }

    private void Update()
    {
        // 1. 死亡优先级最高
        if (isDead)
        {
            stateMachine.Update();
            return;
        }

        // 2. ★ 定身优先级第二：如果被定身，直接 RETURN，完全切断 AI 思考
        if (isFrozen)
        {
            return; 
        }

        // 3. 正常的 AI 状态机更新
        stateMachine.Update();

        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= fightDistance)
            stateMachine.ChangeState(states[StateID.Attacking]);
        else if (distance <= walkDistance)
            stateMachine.ChangeState(states[StateID.Walking]);
        else
            stateMachine.ChangeState(states[StateID.Idle]);
    }

    private void HandleDied()
    {
        if (isDead) return;
        isDead = true;
        
        PlayerManager.Instance.AddPneuma(pneumaReward);
        stateMachine.ChangeState(states[StateID.Die]);
    }

    public float pneumaReward=10f;
}


#region ==== 各个状态实现 ====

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
            agent.speed = 2f; // 你可以根据怪物类型自定义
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

public class StoneFightState : IState
{
    private StoneMonster monster;
    private UnityEngine.AI.NavMeshAgent agent;
    private HandColliderScript handColliderScript;
    private float nextAttackTime;
    private float damageDisableTime;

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
                if (handColliderScript == null)
                {
                    Debug.LogError("HandCollider 上未找到 HandColliderScript 脚本！");
                    collider.gameObject.AddComponent<HandColliderScript>();
                }
                if (handColliderScript != null)
                {
         
                    handColliderScript.EnableDamageDetection(true); // 先关闭，等攻击窗口再开启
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

        nextAttackTime = Time.time;
        damageDisableTime = 0f;
    }

    public void Execute()
    {
        if (monster.player == null) return;

        Vector3 lookDir = monster.player.position - monster.transform.position;
        lookDir.y = 0; // 避免垂直旋转
        if (lookDir.sqrMagnitude > 0.1f)
            monster.transform.rotation = Quaternion.Slerp(monster.transform.rotation, Quaternion.LookRotation(lookDir), 5f * Time.deltaTime);

        if (handColliderScript != null)
        {
            if (Time.time >= nextAttackTime)
            {
                handColliderScript.EnableDamageDetection(true);
                damageDisableTime = Time.time + monster.attackDamageWindow;
                nextAttackTime = Time.time + monster.attackInterval;
            }
            if (damageDisableTime > 0f && Time.time >= damageDisableTime)
            {
                handColliderScript.EnableDamageDetection(false);
                damageDisableTime = 0f;
            }
        }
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
