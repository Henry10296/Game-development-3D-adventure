using UnityEngine;

public class Play : MonoBehaviour
{
    public static Play instance;

    [Header("Lock-On Settings")]
    public LayerMask enemyLayer;          // 敌人所在的层
    public bool isLockingOn = false;      // 是否正在锁敌
    public float lockRotationSpeed = 720f; // 锁敌旋转速度
    private Transform targetEnemy;        // 当前锁定的敌人



    [Header("Movement Settings")]
    public float movementSpeed = 3f;
    public float rotationSpeed = 450f;

    private Animator anim;
    private CharacterController CC;

    // 摄像机方向移动
    Vector3 MovementDirection;

    // 跳跃
    [SerializeField] float fallingSpeed;
    [SerializeField] float jumpForce = 5f;
    int jumpCount = 0;
    int maxJumpCount = 2;

    // 攻击系统
    private int attackIndex = 0;
    private bool isHolding = false;
    private float holdTime = 0f;

    [Header("Charge Settings")]
    public float holdThreshold = 2f;

    [Header("Combo Settings")]
    public int comboThreshold = 3;
    public float comboTimeWindow = 0.8f;
    private int clickCount = 0;
    private float lastClickTime = 0f;

    [Header("Surface Check Settings")] 
    public float surfaceCheckRadius = 0.1f;
    public Vector3 surfaceCheckOffset;
    public bool onSurface;
    public LayerMask surfaceLayer;
    

    // 攻击锁（✔ 只禁止再触发攻击，不禁止移动！）
    private bool isAttacking = false;

    // 武器伤害检测
    [SerializeField] private SwordColliderScript swordCollider;


    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        CC = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        HandleLockOn();   // 锁敌逻辑
        HandleMovement();
        HandleAttack();
        HandleJump();
        ApplyGravity();
        SurfaceCheck();
    }

    // ======================
    //   摄像机方向移动逻辑
    // ======================
    void HandleMovement()
    {

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // 摄像机方向
        Vector3 camForward = Camera.main.transform.forward;
        camForward.y = 0;
        camForward.Normalize();
        Vector3 camRight = Camera.main.transform.right;
        camRight.y = 0;
        camRight.Normalize();

        MovementDirection = camForward * vertical + camRight * horizontal;

        float movementAmount = Mathf.Clamp01(MovementDirection.magnitude);

        // 跑步
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isRunning ? movementSpeed * 2 : movementSpeed;
        float targetBlend = isRunning ? movementAmount * 1f : movementAmount * 0.7f;

        anim.SetFloat("Speed", targetBlend, 0.1f, Time.deltaTime);

        Vector3 finalMove = MovementDirection.normalized * currentSpeed;
        finalMove.y = fallingSpeed;

        if (CC.enabled)
            CC.Move(finalMove * Time.deltaTime);

        // 转向角色
        if (!isLockingOn && movementAmount > 0.01f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(MovementDirection);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                lookRotation,
                rotationSpeed * Time.deltaTime
            );
        }

    }


    #region 攻击与蓄力系统

    void HandleAttack()
    {
        // // 鼠标按下：准备计时蓄力
        if (Input.GetMouseButtonDown(0))
        {
            if (isAttacking) return; // ✔ 只禁止连打，不禁止移动

            isHolding = true;
            holdTime = 0f;

            // 连击计时
            float dt = Time.time - lastClickTime;
            // 如果两次点击间隔在连击窗口时间内，则增加连击数
            if (dt <= comboTimeWindow)
                clickCount++;
            // 否则，重置为第一次点击
            else
                clickCount = 1;

            lastClickTime = Time.time;
        }

        // 长按蓄力
        if (isHolding)
        {
            holdTime += Time.deltaTime;

            // 如果长按时间达到蓄力阈值
            if (holdTime >= holdThreshold)
            {
                anim.SetTrigger("Charge"); // 触发蓄力动画
                Debug.Log("⚡ 蓄力动画");

                isHolding = false;
                clickCount = 0;
                isAttacking = true;   // ✔ 进入攻击锁
            }
        }

        // 松开触发普通攻击或连击
        if (Input.GetMouseButtonUp(0))
        {
            // 只有在【长按时间未达到蓄力阈值】 并且 【当前不在攻击状态】时，才判定为普通攻击/连击
            if (holdTime < holdThreshold && !isAttacking)
            {
                // 如果连击数达到连击阈值
                if (clickCount >= comboThreshold)
                {
                    anim.SetTrigger("ComboAttack"); // 触发连击动画
                    clickCount = 0; // 连击结束，重置连击数
                }
                else
                {
                    PlayNextAttack(); // 播放普通攻击的下一段
                }

                isAttacking = true; // ✔ 进入攻击锁
            }

            // 无论是否触发攻击，鼠标松开时都停止蓄力计时
            isHolding = false;
            holdTime = 0f;
        }

        // 超时自动取消连击 (此行通常放置在 Update() 循环中)
        // 如果上一次点击的时间与现在的时间差超过了连击窗口，则重置连击数
        if (Time.time - lastClickTime > comboTimeWindow)
            clickCount = 0;
    }
    

    void PlayNextAttack()
    {
        string name = "Attack" + (attackIndex + 1);
        anim.SetTrigger(name);
        attackIndex = (attackIndex + 1) % 3;

        // 开启伤害检测
        if (swordCollider != null)
            swordCollider.EnableDamageDetection(true);
    }

#endregion
    // ======================
    //       跳跃系统
    // ======================
    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (CC.isGrounded)
            {
                jumpCount = 1;
                fallingSpeed = jumpForce;
                anim.SetTrigger("Jump");
            }
            else if (jumpCount < maxJumpCount)
            {
                jumpCount++;
                fallingSpeed = jumpForce;
                anim.SetTrigger("DoubleJump");
            }
        }
    }

    // ======================
    //        重力系统
    // ======================
    void ApplyGravity()
    {
        if (CC.isGrounded && fallingSpeed < 0)
        {
            fallingSpeed = -1f;
            jumpCount = 0;
        }
        else
        {
            fallingSpeed += Physics.gravity.y * Time.deltaTime;
        }
    }

    // ======================
    //  动画事件：攻击结束
    // ======================
    public void ResetAttack()
    {
        isAttacking = false;   // ✔ 恢复攻击权限

        if (swordCollider != null)
            swordCollider.EnableDamageDetection(false);
    }

    public bool IsAttacking() => isAttacking;

    // ======================
    //  外部控制（例如剧情过场禁用玩家）
    // ======================
    public void SetControl(bool hasControl)
    {
        if (CC != null)
            CC.enabled = hasControl;

        if (!hasControl)
        {
            isHolding = false;
            holdTime = 0;
            clickCount = 0;
            isAttacking = false;
        }
    }

    void HandleLockOn()
    {
        isLockingOn = Input.GetMouseButton(2); // 按住鼠标中键

        if (isLockingOn)
        {
            // 找到最近敌人
            targetEnemy = FindClosestEnemy();

            if (targetEnemy != null)
            {
                Vector3 directionToEnemy = targetEnemy.position - transform.position;
                directionToEnemy.y = 0; // 只水平旋转
                if (directionToEnemy.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(directionToEnemy);
                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation,
                        targetRotation,
                        lockRotationSpeed * Time.deltaTime
                    );
                }
            }
        }
    }

    Transform FindClosestEnemy()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, 10f, enemyLayer);
        Transform closest = null;
        float minDist = Mathf.Infinity;

        foreach (Collider col in enemies)
        {
            float dist = (col.transform.position - transform.position).sqrMagnitude;
            if (dist < minDist)
            {
                minDist = dist;
                closest = col.transform;
            }
        }

        return closest;
    }



    private void SurfaceCheck()
    {
        onSurface = Physics.CheckSphere(transform.TransformPoint(surfaceCheckOffset),surfaceCheckRadius,surfaceLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.TransformPoint(surfaceCheckOffset), surfaceCheckRadius);
    }
}
