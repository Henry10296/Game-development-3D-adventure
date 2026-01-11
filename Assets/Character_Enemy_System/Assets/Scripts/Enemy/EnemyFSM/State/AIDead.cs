using UnityEngine;

[CreateAssetMenu(fileName = "AIDead", menuName = "StateMachine/State/AIDead")]
public class AIDead : StateActionSO
{
    //TODO: 将来应该重构UI逻辑
    private BossHealthAndEndurance bossHealthAndEndurance;
    
    private CharacterController characterController;
    private EnemyView enemyView;
    private MonoBehaviour[] components;

    [SerializeField] private float destoryTime = 5f;
    [SerializeField] private float downVelocity = 5f;
    
    
    protected override void Init(StateMachineSystem stateMachineSystem)
    {
        base.Init(stateMachineSystem);
        components = stateMachineSystem.GetComponents<MonoBehaviour>();
        characterController = stateMachineSystem.GetComponentInChildren<CharacterController>();
        
        //TODO: 将来应该重构UI逻辑
        bossHealthAndEndurance = stateMachineSystem.GetComponent<BossHealthAndEndurance>();
    }

    public override void OnEnter(StateMachineSystem stateMachineSystem)
    {
        base.OnEnter(stateMachineSystem);
        Debug.Log($"[AIDead] OnEnter bossHealthAndEndurance={(bossHealthAndEndurance != null ? bossHealthAndEndurance.name : "null")}");
        // UI should update before disabling scripts to avoid missing coroutines.
        if (bossHealthAndEndurance != null)
        {
            bossHealthAndEndurance.AppearText();
            bossHealthAndEndurance.DisappearBar();
        }
        DisableAllScripts();
        //延迟destoryTime时间后销毁该对象
        DelayDestoryThisGameObject();
    }

    public override void OnUpdate()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.7f)
        {
            Vector3 currentPosition = transform.position;
            // 计算新的 y 坐标
            float newY = currentPosition.y - (Time.deltaTime * downVelocity);
            // 更新角色的位置
            transform.position = new Vector3(currentPosition.x, newY, currentPosition.z);   
        }
        
        Debug.Log("此时处于死亡状态");
    }

    private void DisableAllScripts()
    {
        string[] disableTypeNames =
        {
            "EnemyMovementController",
            "EnemyCombatController",
            "EnemyAttackDetection",
            "EnemyAttackDetectionArea",
            "EnemyAttackAnimation",
            "EnemyView",
            "EnemySwapWeapon",
            "EnemyNormalAttackClip",
            "EnemyLockOn",
            "StoneBossAttackAnimation",
            "StoneBossAttackDetection",
            "StoneBossWeaponlessAdapter"
        };

        foreach (var component in components)
        {
            if (component == null)
                continue;

            string typeName = component.GetType().Name;
            if (typeName == nameof(StateMachineSystem) ||
                typeName == nameof(BossHealthAndEndurance) ||
                typeName == "EnemyHealth")
            {
                component.enabled = true;
                continue;
            }

            if (System.Array.IndexOf(disableTypeNames, typeName) >= 0)
            {
                component.enabled = false;
            }
        }
        if (characterController != null)
        {
            characterController.enabled = false;
        }
    }

    private void DelayDestoryThisGameObject()
    {
        Timer timer = CachePoolManager.Instance.GetObject("Tool/Timer").GetComponent<Timer>();
        GameObject owner = transform != null ? transform.gameObject : null;
        timer.CreateTime(destoryTime, () =>
        {
            //倒计时结束，销毁该对象
            if (owner != null)
            {
                Destroy(owner);
            }
        });
    }
}
