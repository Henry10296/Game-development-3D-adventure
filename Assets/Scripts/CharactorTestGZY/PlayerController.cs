using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 2f;   // 行走速度
    public float runSpeed = 4f;    // 奔跑速度
    public float gravity = -9.8f;
    public Transform cameraTransform; // 主摄像机（拖入）

    private Animator animator;
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
        HandleActions();
    }

    void HandleMovement()
    {
        // 地面检测
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // 获取输入方向
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(horizontal, 0, vertical);

        if (move.magnitude >= 0.1f)
        {
            // 计算与摄像机方向对齐的角度
            float targetAngle = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            Vector3 moveDir = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;

            // 转向角色
            transform.rotation = Quaternion.Euler(0, targetAngle, 0);

            // 是否按住Shift（跑步）
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            float currentSpeed = isRunning ? runSpeed : walkSpeed;

            // 实际移动
            controller.Move(moveDir.normalized * currentSpeed * Time.deltaTime);

            // 设置动画速度参数
            animator.SetFloat("Speed", isRunning ? 1f : 0.5f, 0.1f, Time.deltaTime);
        }
        else
        {
            // 不移动时速度为0
            animator.SetFloat("Speed", 0f, 0.1f, Time.deltaTime);
        }

        // 重力处理
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleActions()
    {
        // 跳跃动画
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger("Jump");
        }

        // 攻击动画（Bool 控制）
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetBool("Attack", true);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            animator.SetBool("Attack", false);
        }
    }
}
