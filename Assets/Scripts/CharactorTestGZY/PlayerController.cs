using UnityEngine;

public class PlayController : MonoBehaviour
{
    public static PlayController instance;
    public float movementSpeed = 3f;
    Quaternion requiredRotation;
    public float rotationSpeed = 450f;
    Animator anim;
    CharacterController CC;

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

        // ✅ 攻击逻辑（随机播放）
        if (Input.GetMouseButtonDown(0))
        {
            int randomAttack = Random.Range(0, 2); // 0 或 1
            anim.SetInteger("AttackIndex", randomAttack);
            anim.SetTrigger("Attack"); // 触发攻击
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
}