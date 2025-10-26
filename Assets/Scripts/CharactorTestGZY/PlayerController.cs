using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 2f;   // 行走速度
    public float runSpeed = 4f;    // 奔跑速度
    private Animator animator;
    private CharacterController controller;

    private float gravity = -9.8f;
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
        // 是否在地面
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // 方向输入
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        bool isMoving = move.magnitude > 0.1f;

        // 是否按下 Shift（奔跑）
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && isMoving;
        float currentSpeed = isRunning ? runSpeed : (isMoving ? walkSpeed : 0);

        // 移动角色（如果动画带 Root Motion 可关闭此部分）
        controller.Move(move * currentSpeed * Time.deltaTime);

        // 应用重力
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // 更新动画参数
        float animSpeed = isRunning ? 1f : (isMoving ? 0.5f : 0f);
        animator.SetFloat("Speed", animSpeed, 0.1f, Time.deltaTime);
    }

    void HandleActions()
    {
        // 跳跃
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger("Jump");
        }

        // 攻击（改为Bool控制）
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetBool("Attack", true);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            animator.SetBool("Attack", false);
        }

        // 模拟重力（防止飘）
        if (!controller.isGrounded)
            velocity.y += gravity * Time.deltaTime;
        else
            velocity.y = -2f;

        controller.Move(velocity * Time.deltaTime);
    }

}
