using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TimeShiftController : MonoBehaviour
{
    [Header("核心设置")]
    [Tooltip("【关键】请手动把负责渲染画面的主摄像机拖到这里！")]
    public Camera targetCamera; // 👈 这里就是你要的接口
    public bool applyToAllMainCameras = true;

    [Tooltip("在下方绑定按键，默认已设为键盘 V 键")]
    public InputAction timeShiftAction = new InputAction("TimeShift", binding: "<Keyboard>/v");

    [Header("层级设置")]
    [Tooltip("填入我们在 Layer 面板里设置的名字，比如 HiddenWorld")]
    public string hiddenLayerName = "HiddenWorld";

    [Header("特效设置")]
    [Tooltip("拖入场景里的 Global Volume (专门管时空穿越特效的)")]
    public Volume timeShiftVolume;
    public float transitionSpeed = 10f;

    [Header("音效 (可选)")]
    public AudioSource audioSource;
    public AudioClip shiftSound;

    // 内部变量
    private int hiddenLayerIndex;
    private bool isHiddenWorldActive = false;
    private CharacterController characterController;
    private readonly List<Camera> controlledCameras = new();

    private void OnEnable() { timeShiftAction.Enable(); }
    private void OnDisable() { timeShiftAction.Disable(); }

    void Start()
    {
        // 1. 摄像机获取逻辑 (优先使用你拖进去的，没有拖再自动找)
        if (targetCamera == null)
        {
            if (applyToAllMainCameras)
            {
                var mainCameraObjects = GameObject.FindGameObjectsWithTag("MainCamera");
                foreach (var obj in mainCameraObjects)
                {
                    var cam = obj.GetComponent<Camera>();
                    if (cam != null && cam.enabled)
                    {
                        controlledCameras.Add(cam);
                    }
                }
            }
            if (controlledCameras.Count == 0)
            {
                targetCamera = Camera.main;
                if (targetCamera == null) targetCamera = GetComponentInChildren<Camera>();
                if (targetCamera != null)
                {
                    controlledCameras.Add(targetCamera);
                    Debug.LogWarning($"你没有手动赋值摄像机，脚本自动找到了：{targetCamera.name}。如果效果不对，请手动拖拽赋值！");
                }
                else
                {
                    Debug.LogError("严重错误：脚本找不到任何摄像机！请在 Inspector 中手动赋值 Target Camera！");
                    return;
                }
            }
        }
        else
        {
            controlledCameras.Add(targetCamera);
        }

        characterController = GetComponent<CharacterController>();

        // 2. 获取 Layer ID
        hiddenLayerIndex = LayerMask.NameToLayer(hiddenLayerName);
        if (hiddenLayerIndex == -1)
        {
            Debug.LogError($"找不到名为 {hiddenLayerName} 的 Layer！请去 Project Settings -> Tags and Layers 添加！");
            return;
        }

        // 3. 初始化：默认看不见隐藏层
        // 使用 targetCamera 而不是 mainCam
        ApplyCullingMask(false);

        // 4. 物理：忽略碰撞
        Physics.IgnoreLayerCollision(this.gameObject.layer, hiddenLayerIndex, true);

        // 5. 特效归零
        if (timeShiftVolume != null) timeShiftVolume.weight = 0;
    }

    void Update()
    {
        if (timeShiftAction.WasPressedThisFrame())
        {
            ToggleDimension();
        }

        if (timeShiftVolume != null)
        {
            float targetWeight = isHiddenWorldActive ? 1f : 0f;
            timeShiftVolume.weight = Mathf.MoveTowards(timeShiftVolume.weight, targetWeight, Time.deltaTime * transitionSpeed);
        }
    }

    void ToggleDimension()
    {
        isHiddenWorldActive = !isHiddenWorldActive;

        if (isHiddenWorldActive)
        {
            // === 进入隐藏世界 ===
            ApplyCullingMask(true);
            Physics.IgnoreLayerCollision(this.gameObject.layer, hiddenLayerIndex, false);
        }
        else
        {
            // === 回到现实世界 ===
            ApplyCullingMask(false);
            Physics.IgnoreLayerCollision(this.gameObject.layer, hiddenLayerIndex, true);

            ForceFall();
        }

        if (audioSource != null && shiftSound != null)
        {
            audioSource.PlayOneShot(shiftSound);
        }
    }

    void ForceFall()
    {
        if (characterController != null)
        {
            characterController.Move(Vector3.down * 0.05f);
        }
    }

    private void ApplyCullingMask(bool showHiddenLayer)
    {
        int mask = 1 << hiddenLayerIndex;
        foreach (var cam in controlledCameras)
        {
            if (cam == null) continue;
            if (showHiddenLayer)
            {
                cam.cullingMask |= mask;
            }
            else
            {
                cam.cullingMask &= ~mask;
            }
        }
    }
}
