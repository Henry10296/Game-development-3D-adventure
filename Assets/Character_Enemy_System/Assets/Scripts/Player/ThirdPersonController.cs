using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.Serialization;
using UnityEngine.Rendering;
using SCPE; // 后处理引用
using TrailsFX; // 【新增】引入残影插件命名空间

public class ThirdPersonController : MonoBehaviour
{
    #region 组件

    private Transform playerTransform;
    private Animator animator;
    private Transform cameraTransform;
    private CharacterController characterController;
    private PlayerSoundController playerSoundController;
    private CombatControllerBase combatController;

    // --- 后处理特效 (Motion Blur) ---
    [Header("后处理特效 (Motion Blur)")]
    [Tooltip("请把场景中挂载了 Volume 组件的 FX Volume 物体拖进来")]
    public Volume fxVolume;
    private RadialBlur radialBlur;
    [Tooltip("点按突进时的模糊强度 (建议 1.0)")]
    public float dodgeBlurAmount = 1.0f;
    [Tooltip("模糊消失的速度 (值越大消失越快，建议 3-5)")]
    public float blurDecaySpeed = 3f;

    // --- 【新增】残影特效 (Trail) ---
    [Header("残影特效 (Trail FX)")]
    [Tooltip("请把挂载在玩家身上或子物体上的 TrailEffect 组件拖进来")]
    public TrailEffect playerTrail;

    [Tooltip("残影持续生成的时间 (秒)，建议设置为闪避动画的时长，例如 0.5")]
    public float trailGenDuration = 0.5f;

    #endregion

    //角色姿态枚举
    public enum PlayerPosture
    {
        Crouch,
        Stand,
        Falling,
        Jumping,
        Landing,
    }
    [HideInInspector]
    public PlayerPosture playerPosture = PlayerPosture.Stand;

    #region 动画状态机阈值

    private float standThreshold = 0f;
    private float crouchThreshold = 1f;
    private float midairThreshold = 2.2f;
    private float landingThreshold = 1f;

    #endregion

    //角色运动状态枚举
    public enum LocomotionState
    {
        Idle,
        Walk,
        Run,
    }
    [HideInInspector]
    public LocomotionState locomotionState = LocomotionState.Idle;

    #region 角色手持装备

    //角色手持装备状态枚举
    public enum ArmState
    {
        Normal = 0,
        Equip = 1
    }
    [HideInInspector]
    public ArmState armState = ArmState.Normal;

    public GameObject weaponOnBack;
    public GameObject weaponInHand;

    //TODO:检查此处修改
    // public TwoBoneIKConstraint rightHandIKConstraint;

    #endregion


    #region 角色速度

    float crouchSpeed = 0.8f;
    float walkSpeed = 1.27f;
    float runSpeed = 4.2f;

    #endregion

    //角色移动输入
    private Vector2 moveInput;
    //玩家实际移动方向
    private Vector3 playerMovement = Vector3.zero;
    //角色是否可以急停
    [SerializeField]
    private bool canStop = false;
    //角色是否可以旋转

    #region 角色状态

    //角色状态输入
    private bool isRunPressed = false;
    private bool isCrouchPressed = false;
    [FormerlySerializedAs("isEquipPressed")] public bool isEquip = false;
    private bool isKatana = false;
    private bool isGrateSword = false;
    private bool isBow = false;
    private bool isJumpPressed = false;

    #endregion

    #region Animator中动画状态机的哈希值

    private int postureHash;
    private int moveSpeedHash;
    private int turnSpeedHash;
    private int verticalSpeedHash;
    private int jumpTypeHash;
    //private int equipHash;

    #endregion

    #region 角色跳跃相关

    //重力
    public float gravity = -9.81f;
    //角色垂直方向速度
    private float verticalVelocity;
    //角色跳跃高度
    public float maxHeight = 1.5f;
    //玩家空中水平移动速度的缓存值
    private static readonly int CACHE_SIZE = 3;
    //缓存池
    private Vector3[] velCache = new Vector3[CACHE_SIZE];
    //缓存池中最老的向量的索引值
    private int currentCacheIndex = 0;
    //平均速度变量
    private Vector3 averageVelocity = Vector3.zero;
    //下坠时的加速度是上升时加速度的倍数
    public float fallMultiplier = 1.5f;
    //角色是否落地
    [SerializeField]
    private bool isGrounded;
    //射线检测偏移量
    private float groundCheckOffset = 0.5f;
    //角色跳跃时的左右脚
    private float footTween;
    //角色跳跃的CD时间
    private float jumpCD = 0.15f;
    //角色是否处于跳跃CD中
    [SerializeField]
    private bool isLanding = false;
    //角色长按跳跃键时的加速度是普通加速度的倍数
    public float longJumpMultiplier = 2.5f;
    [SerializeField]
    //角色是否可以跌落
    private bool couldFall = false;
    //角色跌落的最小高度，小于此高度则不会切换到跌落姿态
    private float fallHeight = 0.5f;
    //角色跌落时，能够被判定为Landing状态的最小速度
    private float landdingMinVelocity;

    #endregion

    #region 角色音效相关

    //上一帧的动画nornalized时间
    private float lastFootCycle = 0f;

    #endregion

    #region 角色急停相关

    private float currentFootCycle = 0f;

    #endregion

    void Start()
    {
        playerTransform = this.transform;
        animator = this.GetComponent<Animator>();
        cameraTransform = Camera.main.transform;
        characterController = this.GetComponent<CharacterController>();
        playerSoundController = this.GetComponent<PlayerSoundController>();
        combatController = this.GetComponent<CombatControllerBase>();

        // --- 初始化后处理组件 ---
        if (fxVolume != null)
        {
            if (fxVolume.profile.TryGet(out RadialBlur blur))
            {
                radialBlur = blur;
            }
            else
            {
                Debug.LogWarning("注意：FX Volume 中未找到 Radial Blur 配置，请检查 Profile。");
            }
        }

        // --- 【新增】初始化残影组件 ---
        if (playerTrail != null)
        {
            // 游戏开始时默认关闭残影，防止平时走路有拖尾
            playerTrail.active = false;
        }
        else
        {
            // 尝试自动获取
            playerTrail = GetComponentInChildren<TrailEffect>();
            if (playerTrail != null) playerTrail.active = false;
        }

        //获取哈希值
        postureHash = Animator.StringToHash("Posture");
        moveSpeedHash = Animator.StringToHash("MoveSpeed");
        turnSpeedHash = Animator.StringToHash("TurnSpeed");
        verticalSpeedHash = Animator.StringToHash("VerticalSpeed");
        jumpTypeHash = Animator.StringToHash("JumpType");

        //锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;

        //根据最小的跌落高度来计算落地CD速度的阈值（绝对值低于该速度则不计算落地CD）
        landdingMinVelocity = -Mathf.Sqrt(-2 * gravity * fallHeight);
        landdingMinVelocity -= 1f;
    }

    void Update()
    {
        CheckGrounded();
        SwitchPlayerStates();
        CaculateGravity();
        Jump();
        CaculateInputDirection();
        SetupAnimator();
        PlayFootStepSound();
        NoEquipEmergencyStop();

        // 处理模糊特效的自动衰减
        HandleBlurDecay();
    }

    /// <summary>
    /// 控制模糊自动衰减 (让特效慢慢消失)
    /// </summary>
    private void HandleBlurDecay()
    {
        if (radialBlur == null) return;

        if (radialBlur.amount.value > 0.001f)
        {
            radialBlur.amount.value = Mathf.Lerp(radialBlur.amount.value, 0f, Time.deltaTime * blurDecaySpeed);
        }
        else
        {
            radialBlur.amount.value = 0f;
        }
    }

    /// <summary>
    /// 【新增】触发残影的协程
    /// </summary>
    private IEnumerator TriggerTrailEffect()
    {
        if (playerTrail != null)
        {
            // 开启残影记录
            playerTrail.active = true;

            // 等待设定好的时间（例如闪避动作时长）
            yield return new WaitForSeconds(trailGenDuration);

            // 关闭残影记录（已经生成的残影会根据插件设置自动淡出）
            playerTrail.active = false;
        }
    }

    /// <summary>
    /// 更改玩家状态
    /// </summary>
    private void SwitchPlayerStates()
    {
        switch (playerPosture)
        {
            case PlayerPosture.Stand:
                if (verticalVelocity > 0)
                    playerPosture = PlayerPosture.Jumping;
                else if (!isGrounded && couldFall)
                    playerPosture = PlayerPosture.Falling;
                else if (isCrouchPressed)
                    playerPosture = PlayerPosture.Crouch;
                break;

            case PlayerPosture.Crouch:
                if (!isGrounded && couldFall)
                    playerPosture = PlayerPosture.Falling;
                else if (!isCrouchPressed)
                    playerPosture = PlayerPosture.Stand;
                break;

            case PlayerPosture.Falling:
                if (verticalVelocity <= landdingMinVelocity && isGrounded)
                    StartCoroutine(CoolDownJump());
                if (isLanding)
                    playerPosture = PlayerPosture.Landing;
                break;

            case PlayerPosture.Jumping:
                if (verticalVelocity < 0 && isGrounded)
                    StartCoroutine(CoolDownJump());
                if (isLanding)
                    playerPosture = PlayerPosture.Landing;
                break;

            case PlayerPosture.Landing:
                if (!isLanding)
                    playerPosture = PlayerPosture.Stand;
                break;
        }

        if (!isEquip)
            armState = ArmState.Normal;
        else
            if (isEquip) armState = ArmState.Equip;

        if (moveInput.magnitude == 0)
            locomotionState = LocomotionState.Idle;
        else if (isRunPressed)
            locomotionState = LocomotionState.Run;
        else
            locomotionState = LocomotionState.Walk;
    }

    private IEnumerator CoolDownJump()
    {
        landingThreshold = Mathf.Clamp(verticalVelocity, -10, 0);
        landingThreshold /= 20f;
        landingThreshold += 0.5f;
        isLanding = true;

        playerPosture = PlayerPosture.Landing;
        yield return new WaitForSeconds(jumpCD);
        isLanding = false;
    }

    private void CaculateInputDirection()
    {
        Vector3 cameraForwardProjection = new Vector3(cameraTransform.forward.x, 0, cameraTransform.forward.z).normalized;
        playerMovement = cameraForwardProjection * moveInput.y + cameraTransform.right * moveInput.x;
        playerMovement = playerTransform.InverseTransformVector(playerMovement);
    }

    private void SetupAnimator()
    {
        if (playerPosture == PlayerPosture.Stand)
        {
            animator.SetFloat(postureHash, standThreshold, 0.1f, Time.deltaTime);
            switch (locomotionState)
            {
                case LocomotionState.Idle:
                    animator.SetFloat(moveSpeedHash, 0, 0.1f, Time.deltaTime);
                    break;
                case LocomotionState.Walk:
                    animator.SetFloat(moveSpeedHash, playerMovement.magnitude * walkSpeed, 0.1f, Time.deltaTime);
                    break;
                case LocomotionState.Run:
                    animator.SetFloat(moveSpeedHash, playerMovement.magnitude * runSpeed, 0.1f, Time.deltaTime);
                    break;
            }
        }
        else if (playerPosture == PlayerPosture.Crouch)
        {
            animator.SetFloat(postureHash, crouchThreshold, 0.15f, Time.deltaTime);
            switch (locomotionState)
            {
                case LocomotionState.Idle:
                    animator.SetFloat(moveSpeedHash, 0, 0.1f, Time.deltaTime);
                    break;
                default:
                    animator.SetFloat(moveSpeedHash, playerMovement.magnitude * crouchSpeed, 0.1f, Time.deltaTime);
                    break;
            }
        }
        else if (playerPosture == PlayerPosture.Jumping)
        {
            animator.SetFloat(postureHash, midairThreshold, 0.1f, Time.deltaTime);
            animator.SetFloat(verticalSpeedHash, verticalVelocity, 0.1f, Time.deltaTime);
            animator.SetFloat(jumpTypeHash, footTween);
        }
        else if (playerPosture == PlayerPosture.Landing)
        {
            animator.SetFloat(postureHash, landingThreshold, 0.1f, Time.deltaTime);
            switch (locomotionState)
            {
                case LocomotionState.Idle:
                    animator.SetFloat(moveSpeedHash, 0, 0.1f, Time.deltaTime);
                    break;
                case LocomotionState.Walk:
                    animator.SetFloat(moveSpeedHash, playerMovement.magnitude * walkSpeed, 0.1f, Time.deltaTime);
                    break;
                case LocomotionState.Run:
                    animator.SetFloat(moveSpeedHash, playerMovement.magnitude * runSpeed, 0.1f, Time.deltaTime);
                    break;
            }
        }
        else if (playerPosture == PlayerPosture.Falling)
        {
            animator.SetFloat(postureHash, midairThreshold, 0.5f, Time.deltaTime);
            animator.SetFloat(verticalSpeedHash, verticalVelocity, 0.1f, Time.deltaTime);
            animator.SetFloat(jumpTypeHash, footTween);
        }

        if (armState == ArmState.Normal || armState == ArmState.Equip)
        {
            float rad = Mathf.Atan2(playerMovement.x, playerMovement.z);
            animator.SetFloat(turnSpeedHash, rad * 1.3f, 0.1f, Time.deltaTime);
            playerTransform.Rotate(0, rad * 240 * Time.deltaTime, 0);
        }
    }

    private void Jump()
    {
        if ((playerPosture == PlayerPosture.Stand || playerPosture == PlayerPosture.Crouch) && isJumpPressed && verticalVelocity < 2f)
        {
            playerSoundController.PlayJumpEffortSound();
            verticalVelocity = Mathf.Sqrt(-2 * gravity * maxHeight);
            animator.SetFloat(verticalSpeedHash, verticalVelocity);
            footTween = Random.value > 0.5 ? 1f : -1f;
        }
    }

    private Vector3 AverageVelocity(Vector3 newVel)
    {
        velCache[currentCacheIndex] = newVel;
        currentCacheIndex++;
        currentCacheIndex %= CACHE_SIZE;

        Vector3 average = Vector3.zero;
        foreach (Vector3 vel in velCache)
        {
            average += vel;
        }
        return average / CACHE_SIZE;
    }

    private void OnAnimatorMove()
    {
        // 增加安全锁
        if (characterController == null || !characterController.enabled)
            return;

        if (playerPosture != PlayerPosture.Jumping)
        {
            Vector3 playerDeltaMovement = animator.deltaPosition;
            playerDeltaMovement.y = verticalVelocity * Time.deltaTime;
            characterController.Move(playerDeltaMovement);
            averageVelocity = AverageVelocity(animator.velocity);
        }
        else
        {
            averageVelocity.y = verticalVelocity;
            Vector3 playerDeltaMovement = averageVelocity * Time.deltaTime;
            characterController.Move(playerDeltaMovement);
        }
    }

    private void CaculateGravity()
    {
        if (playerPosture != PlayerPosture.Jumping && playerPosture != PlayerPosture.Falling)
        {
            if (!isGrounded)
                verticalVelocity += gravity * fallMultiplier * Time.deltaTime;
            else
                verticalVelocity = gravity * Time.deltaTime;
        }
        else
        {
            if (verticalVelocity <= 0)
                verticalVelocity += gravity * fallMultiplier * Time.deltaTime;
            else
            {
                if (isJumpPressed)
                    verticalVelocity += gravity * Time.deltaTime;
                else
                    verticalVelocity += gravity * longJumpMultiplier * Time.deltaTime;
            }
        }
    }

    private void CheckGrounded()
    {
        if (Physics.SphereCast(playerTransform.position + (Vector3.up * groundCheckOffset), characterController.radius,
                Vector3.down, out RaycastHit hit,
                groundCheckOffset - characterController.radius + 1.5f * characterController.skinWidth))
        {
            if (hit.collider.gameObject.CompareTag("Ground"))
            {
                isGrounded = true;
                couldFall = false;
            }
        }
        else
        {
            isGrounded = false;
            couldFall = !Physics.Raycast(playerTransform.position, Vector3.down, fallHeight);
        }
    }

    private void PlayFootStepSound()
    {
        if (playerPosture != PlayerPosture.Jumping && playerPosture != PlayerPosture.Falling)
        {
            if (locomotionState == LocomotionState.Walk || locomotionState == LocomotionState.Run)
            {
                float currentFootCycle = Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, 1f);
                if ((lastFootCycle < 0.1f && currentFootCycle >= 0.1f) ||
                    (lastFootCycle < 0.6f && currentFootCycle >= 0.6f))
                {
                    playerSoundController.PlayFootStepSound();
                }
                lastFootCycle = currentFootCycle;
            }
        }
    }

    public void NoEquipEmergencyStop()
    {
        if (locomotionState == LocomotionState.Run && armState == ArmState.Normal)
            canStop = true;
        else if (animator.velocity.magnitude < 3.5f)
            canStop = false;

        if (canStop && moveInput is { x: 0, y: 0 })
        {
            currentFootCycle = Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, 1f);
            if (currentFootCycle >= 0f && currentFootCycle < 0.5f)
                animator.SetTrigger("StopRight");
            else if (currentFootCycle >= 0.5f && currentFootCycle < 1f)
                animator.SetTrigger("StopLeft");
            canStop = false;
        }
    }


    #region 公共接口

    public float GetWalkSpeed() => walkSpeed;
    public float GetRunSpeed() => runSpeed;
    public Vector3 GetPlayerMovement() => playerMovement;
    public Vector2 GetMoveInput() => moveInput;

    #endregion

    #region 玩家输入相关

    public void GetMoveInput(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    public void GetRunInput(InputAction.CallbackContext ctx)
    {
        if (ctx.interaction is HoldInteraction)
        {
            // 长按：跑步状态
            isRunPressed = ctx.ReadValueAsButton();
        }
        else if (ctx.interaction is TapInteraction)
        {
            // 点按：闪避突进
            if (isGrounded && armState == ArmState.Normal)
            {
                animator.SetTrigger("Roll");

      
                PlayDodgeEffects();
            }
        }
    }

    public void GetCrouchInput(InputAction.CallbackContext ctx)
    {
        if (ctx.started) isCrouchPressed = !isCrouchPressed;
    }
    public void GetEquipInput(InputAction.CallbackContext ctx)
    {
        if (ctx.started) { }
    }
    public void GetJumpInput(InputAction.CallbackContext ctx)
    {
        isJumpPressed = ctx.ReadValueAsButton();
    }


    // PlayerCombatController 调用
    public void PlayDodgeEffects()
    {
        // 动态模糊
        if (radialBlur != null)
        {
            radialBlur.amount.value = dodgeBlurAmount;
        }

        // 残影
        StartCoroutine(TriggerTrailEffect());
    }

    #endregion
}