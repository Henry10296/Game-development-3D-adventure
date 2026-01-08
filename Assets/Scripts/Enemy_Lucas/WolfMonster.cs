using System.Collections;
using System.Collections.Generic;
using Test_script;
using UnityEngine;
using UnityEngine.AI; // 引用 AI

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

    // 生命与死亡标记
    private EnemyHealth health;
    private NavMeshAgent agent; // 缓存 Agent
    
    // 状态标记
    private bool isDead = false;
    public bool isFrozen = false; // ★ 新增：定身开关
    private Coroutine freezeCoroutine;

    [Header("Blend Tree 配置")]
    public string speedParamName = "Speed";   
    public float walkBlendValue = 0.5f;       
    public float runBlendValue  = 1.0f;       
    public float blendDampTime  = 0.1f;       

    [HideInInspector] public float currentBlend;  
    [HideInInspector] public float targetBlend; 
    
    public float pneumaReward=10f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        stateMachine = new StateMachine();

        // 获取 EnemyHealth 并订阅死亡事件
        health = GetComponent<EnemyHealth>();
        if (health == null)
        {
            Debug.LogError("[WolfMonster] 缺少 EnemyHealth 组件！");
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
        if (isDead) return;

        if (freezeCoroutine != null) StopCoroutine(freezeCoroutine);
        freezeCoroutine = StartCoroutine(FreezeRoutine(duration));
    }

    // ★★★ 绝对定身逻辑 ★★★
    IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;

        // 1. 物理刹车
        if (agent != null && agent.isOnNavMesh)
        {
            agent.velocity = Vector3.zero;
            agent.isStopped = true;
            agent.updatePosition = false;
            agent.updateRotation = false;
            agent.ResetPath();
        }

        // 2. 动画暂停
        float originalAnimSpeed = 1f;
        if (animator != null)
        {
            originalAnimSpeed = animator.speed;
            animator.speed = 0f; 
        }

        yield return new WaitForSeconds(duration);

        // 3. 恢复
        if (!isDead)
        {
            isFrozen = false;
            if (animator != null) animator.speed = originalAnimSpeed;

            if (agent != null && agent.isOnNavMesh)
            {
                agent.updatePosition = true;
                agent.updateRotation = true;
                agent.isStopped = false;
                // 速度会在 WalkingState 的 Execute 里被 BlendTree 逻辑重新接管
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

        // 2. ★ 定身优先级第二
        if (isFrozen)
        {
            return; // 彻底切断 AI 思考
        }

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

        // ★ 如果死的时候正在被定身，必须强制解除
        if (isFrozen)
        {
            if (freezeCoroutine != null) StopCoroutine(freezeCoroutine);
            isFrozen = false;
            if (animator != null) animator.speed = 1f;
            if (agent != null) { agent.updatePosition = true; agent.updateRotation = true; }
        }

        isDead = true;
        
        PlayerManager.Instance.AddPneuma(pneumaReward);
        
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
            // ★ 修复：如果是被定身状态切进来（虽然 Update 拦截了不太可能，但保险起见），不开启 Agent
            if (!monster.isFrozen)
            {
                agent.isStopped = false;
                agent.speed = 3f; 
            }
        }

        monster.currentBlend = monster.runBlendValue;
        monster.targetBlend  = monster.runBlendValue;
    }

    public void Execute()
    {
        // ★ 核心修复：定身时禁止 BlendTree 计算和位移
        if (monster.isFrozen) return;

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

        // ===== 2. BlendTree 计算 =====
        float distance = Vector3.Distance(monster.transform.position, monster.player.position);

        float t = Mathf.InverseLerp(monster.fightDistance, monster.walkDistance, distance);
        monster.targetBlend = Mathf.Lerp(monster.runBlendValue, monster.walkBlendValue, t);
        
        monster.animator.SetFloat("Speed", monster.targetBlend, 0.1f, Time.deltaTime);
        
        // 同步 Agent 速度
        float maxMoveSpeed = 10f;   
        float minMoveSpeed = 3.5f; 
        float moveSpeed = Mathf.Lerp(minMoveSpeed, maxMoveSpeed, Mathf.InverseLerp(
            monster.walkBlendValue,
            monster.runBlendValue,
            monster.targetBlend
        ));
        agent.speed = moveSpeed;
    }

    public void Exit()
    {
        if (agent != null)
            agent.isStopped = true;

        monster.animator.SetBool("isWalk", false);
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
        if(agent != null) agent.SetDestination(monster.transform.position);

        Collider[] colliders = monster.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            if (collider.gameObject.name == "HandCollider") 
            {
                handColliderScript = collider.GetComponent<HandColliderScript>();
                if (handColliderScript != null) handColliderScript.EnableDamageDetection(true);
                break; 
            }
        }
    }

    public void Execute()
    {
        // ★ 修复：定身时禁止旋转
        if (monster.isFrozen) return;

        if (monster.player == null) return;

        Vector3 lookDir = monster.player.position - monster.transform.position;
        lookDir.y = 0; 
        if (lookDir.sqrMagnitude > 0.1f)
            monster.transform.rotation = Quaternion.Slerp(monster.transform.rotation, Quaternion.LookRotation(lookDir), 5f * Time.deltaTime);
    }

    public void Exit()
    {
        if (handColliderScript != null) handColliderScript.EnableDamageDetection(false);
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
        if (agent != null)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        foreach (var c in allColliders) c.enabled = false;

        monster.animator.SetBool("isIdle",  false);
        monster.animator.SetBool("isWalk",  false);
        monster.animator.SetBool("isFight", false);
        monster.animator.SetTrigger("isDie");

         Object.Destroy(monster.gameObject, 4f); // 配合消融延迟
    }

    public void Execute() { }
    public void Exit() { }
}

#endregion