using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // 目标（玩家）
    public Vector3 offset = new Vector3(0, 2.5f, -4f); // 相机相对玩家的位置
    public float sensitivity = 3f; // 鼠标灵敏度
    public float distance = 4f;    // 摄像机距离
    public float minY = -40f;      // 俯视角度限制
    public float maxY = 80f;       // 仰视角度限制

    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;  // 锁定鼠标
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 鼠标输入
        rotationX += Input.GetAxis("Mouse X") * sensitivity;
        rotationY -= Input.GetAxis("Mouse Y") * sensitivity;
        rotationY = Mathf.Clamp(rotationY, minY, maxY);

        // 计算旋转角度
        Quaternion rotation = Quaternion.Euler(rotationY, rotationX, 0);

        // 计算相机位置
        Vector3 desiredPosition = target.position + rotation * offset;
        transform.position = desiredPosition;
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
