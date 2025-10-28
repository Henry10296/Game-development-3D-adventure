using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 2f;        // 行走速度
    public float runSpeed = 4f;         // 奔跑速度
    public float gravity = -9.8f;
    public float rotationSpeed = 720f;  // 角色平滑旋转速度（角度/秒）

    [Header("Camera Reference")]
    public Transform cameraTransform;   // 主摄像机（拖入）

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

        // 获取输入
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 moveInput = new Vector3(horizontal, 0, vertical).normalized;

        if (moveInput.magnitude >= 0.1f)
        {
            // 计算与摄像机方向对齐的目标旋转角度
            float targetAngle = Mathf.Atan2(moveInput.x, moveInput.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            float smoothedAngle = Mathf.LerpAngle(transform.eulerAngles.y, targetAngle, rotationSpeed * Time.deltaTime / 360f);

            // 应用平滑旋转
            transform.rotation = Quaternion.Euler(0f, smoothedAngle, 0f);

            // 计算移动方向
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            // 判断是否按住Shift（跑步）
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            float currentSpeed = isRunning ? runSpeed : walkSpeed;

            // 实际移动
            controller.Move(moveDir.normalized * currentSpeed * Time.deltaTime);

            // 动画参数
            animator.SetFloat("Speed", isRunning ? 1f : 0.5f, 0.1f, Time.deltaTime);
        }
        else
        {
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
