using UnityEngine;

public class Play : MonoBehaviour
{
    public static Play instance;
    public float movementSpeed = 3f;
    Quaternion requiredRotation;
    public float rotationSpeed = 450f;
    Animator anim;
    CharacterController CC;

    [SerializeField] float fallingSpeed;
    [SerializeField] float jumpForce = 5f;
    int jumpCount = 0;
    int maxJumpCount = 2;

    private bool isAttacking = false;

    // ✅ 引用剑的碰撞脚本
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

        // ✅ 攻击逻辑
        if (Input.GetMouseButtonDown(0))
        {
            if (!isAttacking)
            {
                isAttacking = true;
                anim.SetTrigger("Attack");

                // ✅ 攻击开始时启用伤害检测
                if (swordCollider != null)
                    swordCollider.EnableDamageDetection(true);
            }
        }

        // ✅ 跳跃逻辑
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (CC.isGrounded)
            {
                jumpCount = 1;
                fallingSpeed = jumpForce;
                Debug.Log(jumpCount);
                anim.SetTrigger("Jump");
            }
            else if (!CC.isGrounded && jumpCount < maxJumpCount && jumpCount > 0)
            {
                jumpCount++;
                fallingSpeed = jumpForce;
                Debug.Log(jumpCount);
                anim.SetTrigger("DoubleJump");
            }
        }

        if (CC.isGrounded && fallingSpeed < 0)
        {
            fallingSpeed = -1f;
            jumpCount = 0;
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

    // ✅ 动画事件调用（在动画最后一帧添加事件）
    public void ResetAttack()
    {
        isAttacking = false;

        // ✅ 攻击结束时关闭伤害检测
        if (swordCollider != null)
            swordCollider.EnableDamageDetection(false);
    }

    public void SetControl(bool hasControl)
    {
        CC.enabled = hasControl;
    }

    public bool IsAttacking()
    {
        return isAttacking;
    }
}