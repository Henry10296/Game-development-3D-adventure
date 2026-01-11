using UnityEngine;
using UnityEngine.Rendering; // 用于控制 Volume

public class TimeShiftController : MonoBehaviour
{
    [Header("层级设置")]
    [Tooltip("填入我们在 Layer 面板里设置的名字，比如 HiddenWorld")]
    public string hiddenLayerName = "HiddenWorld";

    [Header("特效设置")]
    [Tooltip("拖入场景里的 Global Volume (专门管时空穿越特效的)")]
    public Volume timeShiftVolume;
    public float transitionSpeed = 10f; // 切换速度，泰坦陨落风格需要很快

    [Header("音效 (可选)")]
    public AudioSource audioSource;
    public AudioClip shiftSound;

    // 内部变量
    private Camera mainCam;
    private int hiddenLayerIndex;
    private int defaultMask; // 原始的相机遮罩
    private bool isHiddenWorldActive = false; // 当前是否处于“隐藏世界”

    void Start()
    {
        mainCam = Camera.main;
        if (mainCam == null) mainCam = GetComponentInChildren<Camera>();

        // 1. 获取 Layer 的数字 ID
        hiddenLayerIndex = LayerMask.NameToLayer(hiddenLayerName);
        if (hiddenLayerIndex == -1)
        {
            Debug.LogError($"找不到名为 {hiddenLayerName} 的 Layer！请去 Project Settings -> Tags and Layers 添加！");
            return;
        }

        // 2. 记录相机原本能看到什么
        defaultMask = mainCam.cullingMask;

        // 3. 初始化状态：默认是“看不见隐藏路”的
        // 先把 HiddenWorld 从相机遮罩里剔除
        mainCam.cullingMask &= ~(1 << hiddenLayerIndex);

        // 物理上：忽略玩家层和 HiddenWorld 层的碰撞 (假设玩家在 Default 层，或者你可以指定 Player 层)
        // 这里的 gameObject.layer 获取的是玩家当前的层
        Physics.IgnoreLayerCollision(this.gameObject.layer, hiddenLayerIndex, true);

        // 特效归零
        if (timeShiftVolume != null) timeShiftVolume.weight = 0;
    }

    void Update()
    {
        // 按下 Tab 键切换
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleDimension();
        }

        // 处理特效的平滑过渡
        if (timeShiftVolume != null)
        {
            float targetWeight = isHiddenWorldActive ? 1f : 0f;
            timeShiftVolume.weight = Mathf.Lerp(timeShiftVolume.weight, targetWeight, Time.deltaTime * transitionSpeed);
        }
    }

    void ToggleDimension()
    {
        isHiddenWorldActive = !isHiddenWorldActive;

        if (isHiddenWorldActive)
        {
            // === 进入隐藏世界 (看见路，能踩上去) ===

            // 1. 视觉：把 HiddenWorld 加回相机的渲染列表
            // 使用按位或运算 (|=) 开启该层
            mainCam.cullingMask |= (1 << hiddenLayerIndex);

            // 2. 物理：恢复碰撞
            // false 表示“不忽略”，也就是“开启碰撞”
            Physics.IgnoreLayerCollision(this.gameObject.layer, hiddenLayerIndex, false);
        }
        else
        {
            // === 回到现实世界 (路消失，会掉下去) ===

            // 1. 视觉：从相机渲染列表移除
            // 使用按位与非运算 (&= ~) 关闭该层
            mainCam.cullingMask &= ~(1 << hiddenLayerIndex);

            // 2. 物理：忽略碰撞
            // true 表示“忽略碰撞”
            Physics.IgnoreLayerCollision(this.gameObject.layer, hiddenLayerIndex, true);
        }

        // 播放音效
        if (audioSource != null && shiftSound != null)
        {
            audioSource.PlayOneShot(shiftSound);
        }
    }
}