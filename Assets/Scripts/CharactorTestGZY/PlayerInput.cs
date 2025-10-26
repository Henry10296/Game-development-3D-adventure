using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool IsRunning { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool AttackPressed { get; private set; }

    void Update()
    {
        // 方向输入 (WASD)
        MoveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        MoveInput.Normalize();

        // 奔跑输入 (Shift)
        IsRunning = Input.GetKey(KeyCode.LeftShift);

        // 跳跃输入 (Space)
        JumpPressed = Input.GetKeyDown(KeyCode.Space);

        // 攻击输入 (鼠标左键)
        AttackPressed = Input.GetMouseButtonDown(0);
    }
}
