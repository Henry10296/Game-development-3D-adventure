using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 2f;        // �����ٶ�
    public float runSpeed = 4f;         // �����ٶ�
    public float gravity = -9.8f;
    public float rotationSpeed = 720f;  // ��ɫƽ����ת�ٶȣ��Ƕ�/�룩

    [Header("Camera Reference")]
    public Transform cameraTransform;   // ������������룩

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
        // ������
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // ��ȡ����
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 moveInput = new Vector3(horizontal, 0, vertical).normalized;

        if (moveInput.magnitude >= 0.1f)
        {
            // �������������������Ŀ����ת�Ƕ�
            float targetAngle = Mathf.Atan2(moveInput.x, moveInput.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            float smoothedAngle = Mathf.LerpAngle(transform.eulerAngles.y, targetAngle, rotationSpeed * Time.deltaTime / 360f);

            // Ӧ��ƽ����ת
            transform.rotation = Quaternion.Euler(0f, smoothedAngle, 0f);

            // �����ƶ�����
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            // �ж��Ƿ�סShift���ܲ���
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            float currentSpeed = isRunning ? runSpeed : walkSpeed;

            // ʵ���ƶ�
            controller.Move(moveDir.normalized * currentSpeed * Time.deltaTime);

            // ��������
            animator.SetFloat("Speed", isRunning ? 1f : 0.5f, 0.1f, Time.deltaTime);
        }
        else
        {
            animator.SetFloat("Speed", 0f, 0.1f, Time.deltaTime);
        }

        // ��������
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleActions()
    {
        // ��Ծ����
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger("Jump");
        }

        // ����������Bool ���ƣ�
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
