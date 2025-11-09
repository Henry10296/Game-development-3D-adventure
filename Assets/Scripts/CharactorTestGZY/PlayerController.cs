using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;
    public float movementSpeed = 3f;
    Quaternion requiredRotation;
    public float rotationSpeed = 450f;
    Animator anim;
    CharacterController CC;

    // ✅ 攻击
    private int attackIndex = 0; // 当前攻击序号（0,1,2循环）
    private bool isHolding = false;
    private float holdTime = 0f;

    [Header("Charge Settings")]
    public float holdThreshold = 2f; // 按住多久进入蓄力（秒）

    [Header("Combo Settings")]
    public int comboThreshold = 3; // 连按几次触发连击
    public float comboTimeWindow = 0.8f; // 连击时间窗口（秒）
    private int clickCount = 0; // 当前连续点击次数
    private float lastClickTime = 0f; // 上次点击的时间

    // ✅ 跳跃
    [SerializeField] float fallingSpeed;
    [SerializeField] float jumpForce = 5f; // 起跳力度
    int jumpCount = 0; // 当前跳跃次数
    int maxJumpCount = 2; // 允许两次跳跃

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
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 camForward = Camera.main.transform.forward;
        camForward.y = 0;
        camForward.Normalize();
        Vector3 camRight = Camera.main.transform.right;
        camRight.y = 0;
        camRight.Normalize();

        Vector3 MovementDirection = (camForward * vertical) + (camRight * horizontal);
        float movementAmount = Mathf.Clamp01(MovementDirection.magnitude);

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed;
        float targetBlend;

        if (isRunning)
        {
            currentSpeed = movementSpeed * 2;
            targetBlend = movementAmount * 1f;
        }
        else
        {
            currentSpeed = movementSpeed;
            targetBlend = movementAmount * 0.7f;
        }

        anim.SetFloat("Speed", targetBlend, 0.1f, Time.deltaTime);

        // ✅ 攻击
        // 按下鼠标左键：开始计时
        if (Input.GetMouseButtonDown(0))
        {
            isHolding = true;
            holdTime = 0f;

            // 🔥 连击检测
            float timeSinceLastClick = Time.time - lastClickTime;

            // 如果在时间窗口内点击，计数+1
            if (timeSinceLastClick <= comboTimeWindow)
            {
                clickCount++;
            }
            else
            {
                // 超时了，重置计数
                clickCount = 1;
            }

            lastClickTime = Time.time;
            Debug.Log($"🎯 连击计数：{clickCount}");
        }

        // 持续按住鼠标
        if (isHolding)
        {
            holdTime += Time.deltaTime;

            // 达到阈值：触发蓄力动画
            if (holdTime >= holdThreshold)
            {
                anim.SetTrigger("Charge"); // 播放蓄力动画
                Debug.Log("⚡ 进入蓄力动画");
                isHolding = false; // 防止重复触发
                clickCount = 0; // 重置连击
            }
        }

        // 松开鼠标前未达阈值：普通攻击或连击
        if (Input.GetMouseButtonUp(0))
        {
            if (holdTime < holdThreshold)
            {
                // 🔥 判断是否触发连击
                if (clickCount >= comboThreshold)
                {
                    PlayComboAttack();
                    clickCount = 0; // 重置连击计数
                }
                else
                {
                    PlayNextAttack();
                }
            }
            isHolding = false;
            holdTime = 0f;
        }

        // 🔥 自动重置连击计数（超时）
        if (Time.time - lastClickTime > comboTimeWindow)
        {
            if (clickCount > 0)
            {
                clickCount = 0;
                Debug.Log("🕒 连击超时，计数重置");
            }
        }

        // ✅ 跳跃逻辑
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (CC.isGrounded)
            {
                // 第一次跳跃
                jumpCount = 1;
                fallingSpeed = jumpForce;
                anim.SetTrigger("Jump");
            }
            else if (jumpCount < maxJumpCount)
            {
                // 二段跳
                jumpCount++;
                fallingSpeed = jumpForce;
                anim.SetTrigger("DoubleJump");
            }
        }

        // ✅ 重力与落地检测
        if (CC.isGrounded && fallingSpeed < 0)
        {
            fallingSpeed = -1f;
            jumpCount = 0; // 落地后重置跳跃次数
        }
        else
        {
            fallingSpeed += (Physics.gravity.y * Time.deltaTime);
        }

        Vector3 finalMove = MovementDirection.normalized * currentSpeed;
        finalMove.y = fallingSpeed;

        if (CC.enabled)
        {
            CC.Move(finalMove * Time.deltaTime);
        }

        if (movementAmount > 0.01f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(MovementDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        }
    }

    public void SetControl(bool hasControl)
    {
        CC.enabled = hasControl;
    }

    void PlayNextAttack()
    {
        // 当前攻击编号对应 Trigger 名称
        string triggerName = "Attack" + (attackIndex + 1);

        // 触发动画
        anim.SetTrigger(triggerName);

        // 切换到下一个（循环）
        attackIndex = (attackIndex + 1) % 3;
    }

    //  新增：播放连击动画
    void PlayComboAttack()
    {
        anim.SetTrigger("ComboAttack"); // 你的连击动画 Trigger
        Debug.Log("💥 触发连击动画！");
        attackIndex = 0; // 连击后重置普通攻击序列
    }
}