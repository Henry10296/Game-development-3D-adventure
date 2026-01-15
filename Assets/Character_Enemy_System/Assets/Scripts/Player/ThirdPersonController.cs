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
using UnityEngine.Rendering; // For Volume
using SCPE; // For RadialBlur
using TrailsFX; // For TrailEffect

public class ThirdPersonController : MonoBehaviour
{
    #region 组件

    private Transform playerTransform;
    private Animator animator;
    private Transform cameraTransform;
    private CharacterController characterController;
    private PlayerSoundController playerSoundController;
    private CombatControllerBase combatController;

    #endregion

    #region Visual Effects

    [Header("Motion Blur Effect")]
    [Tooltip("Please drag the FX Volume object from the scene here")]
    public Volume fxVolume;
    private RadialBlur radialBlur;

    [Tooltip("Blur intensity on dodge tap (Recommended 1.0)")]
    public float dodgeBlurAmount = 1.0f;

    [Tooltip("Speed at which blur fades (Higher is faster, Recommended 3-5)")]
    public float blurDecaySpeed = 3f;

    [Header("Trail Effect")]
    [Tooltip("Drag the TrailEffect component from the player or child object here")]
    public TrailEffect playerTrail;

    [Tooltip("Duration of trail generation (Seconds), match with dodge animation length, e.g. 0.5")]
    public float trailGenDuration = 0.5f;

    #endregion

    //Character posture enum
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

    #region Animator Thresholds

    private float standThreshold = 0f;
    private float crouchThreshold = 1f;
    private float midairThreshold = 2.2f;
    private float landingThreshold = 1f;

    #endregion

    //Locomotion state enum
    public enum LocomotionState
    {
        Idle,
        Walk,
        Run,
    }
    [HideInInspector]
    public LocomotionState locomotionState = LocomotionState.Idle;

    #region Character Equipment

    public enum ArmState
    {
        Normal = 0,
        Equip = 1
    }
    [HideInInspector]
    public ArmState armState = ArmState.Normal;

    public GameObject weaponOnBack;
    public GameObject weaponInHand;

    //TODO: Check modification here
    // public TwoBoneIKConstraint rightHandIKConstraint;

    #endregion


    #region Character Speed

    float crouchSpeed = 0.8f;
    float walkSpeed = 1.27f;
    float runSpeed = 4.2f;

    #endregion

    //Movement input
    private Vector2 moveInput;
    //Actual movement direction
    private Vector3 playerMovement = Vector3.zero;
    //Can emergency stop
    [SerializeField]
    private bool canStop = false;

    #region Character State

    private bool isRunPressed = false;
    private bool isCrouchPressed = false;
    [FormerlySerializedAs("isEquipPressed")] public bool isEquip = false;
    private bool isKatana = false;
    private bool isGrateSword = false;
    private bool isBow = false;
    private bool isJumpPressed = false;

    #endregion

    #region Animator Hashes

    private int postureHash;
    private int moveSpeedHash;
    private int turnSpeedHash;
    private int verticalSpeedHash;
    private int jumpTypeHash;
    //private int equipHash;

    #endregion

    #region Jumping

    public float gravity = -9.81f;
    private float verticalVelocity;
    public float maxHeight = 1.5f;
    private static readonly int CACHE_SIZE = 3;
    private Vector3[] velCache = new Vector3[CACHE_SIZE];
    private int currentCacheIndex = 0;
    private Vector3 averageVelocity = Vector3.zero;
    public float fallMultiplier = 1.5f;
    [SerializeField]
    private bool isGrounded;
    private float groundCheckOffset = 0.5f;
    private float footTween;
    private float jumpCD = 0.15f;
    [SerializeField]
    private bool isLanding = false;
    public float longJumpMultiplier = 2.5f;
    [SerializeField]
    private bool couldFall = false;
    private float fallHeight = 0.5f;
    private float landdingMinVelocity;

    #endregion

    #region Audio

    private float lastFootCycle = 0f;

    #endregion

    #region Emergency Stop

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

        // --- Initialize Visual Effects ---

        // Initialize Motion Blur
        if (fxVolume != null)
        {
            if (fxVolume.profile.TryGet(out RadialBlur blur))
            {
                radialBlur = blur;
            }
            else
            {
                Debug.LogWarning("Note: Radial Blur effect not found in assigned FX Volume profile.");
            }
        }

        // Initialize Trail Effect
        if (playerTrail != null)
        {
            playerTrail.active = false; // Ensure it's off by default
        }
        else
        {
            playerTrail = GetComponentInChildren<TrailEffect>();
            if (playerTrail != null) playerTrail.active = false;
        }

        // -------------------------------

        postureHash = Animator.StringToHash("Posture");
        moveSpeedHash = Animator.StringToHash("MoveSpeed");
        turnSpeedHash = Animator.StringToHash("TurnSpeed");
        verticalSpeedHash = Animator.StringToHash("VerticalSpeed");
        jumpTypeHash = Animator.StringToHash("JumpType");

        Cursor.lockState = CursorLockMode.Locked;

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

        // Handle decay of motion blur effect
        HandleBlurDecay();
    }

    /// <summary>
    /// Handles the smooth decay of the motion blur effect back to 0.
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
    /// Coroutine to activate trail effect for a set duration.
    /// </summary>
    private IEnumerator TriggerTrailEffect()
    {
        if (playerTrail != null)
        {
            playerTrail.active = true;
            yield return new WaitForSeconds(trailGenDuration);
            playerTrail.active = false;
        }
    }

    private void SwitchPlayerStates()
    {
        switch (playerPosture)
        {
            case PlayerPosture.Stand:
                if (verticalVelocity > 0)
                {
                    playerPosture = PlayerPosture.Jumping;
                }
                else if (!isGrounded && couldFall)
                {
                    playerPosture = PlayerPosture.Falling;
                }
                else if (isCrouchPressed)
                {
                    playerPosture = PlayerPosture.Crouch;
                }
                break;

            case PlayerPosture.Crouch:
                if (!isGrounded && couldFall)
                {
                    playerPosture = PlayerPosture.Falling;
                }
                else if (!isCrouchPressed)
                {
                    playerPosture = PlayerPosture.Stand;
                }
                break;

            case PlayerPosture.Falling:
                if (verticalVelocity <= landdingMinVelocity && isGrounded)
                {
                    StartCoroutine(CoolDownJump());
                }
                if (isLanding)
                {
                    playerPosture = PlayerPosture.Landing;
                }
                break;

            case PlayerPosture.Jumping:
                if (verticalVelocity < 0 && isGrounded)
                {
                    StartCoroutine(CoolDownJump());
                }
                if (isLanding)
                {
                    playerPosture = PlayerPosture.Landing;
                }
                break;

            case PlayerPosture.Landing:
                if (!isLanding)
                {
                    playerPosture = PlayerPosture.Stand;
                }
                break;
        }

        if (!isEquip)
        {
            armState = ArmState.Normal;
        }
        else
        {
            if (isEquip)
                armState = ArmState.Equip;
        }

        if (moveInput.magnitude == 0)
        {
            locomotionState = LocomotionState.Idle;
        }
        else if (isRunPressed)
        {
            locomotionState = LocomotionState.Run;
        }
        else
        {
            locomotionState = LocomotionState.Walk;
        }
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
            {
                verticalVelocity += gravity * fallMultiplier * Time.deltaTime;
            }
            else
            {
                verticalVelocity = gravity * Time.deltaTime;
            }
        }
        else
        {
            if (verticalVelocity <= 0)
            {
                verticalVelocity += gravity * fallMultiplier * Time.deltaTime;
            }
            else
            {
                if (isJumpPressed)
                {
                    verticalVelocity += gravity * Time.deltaTime;
                }
                else
                {
                    verticalVelocity += gravity * longJumpMultiplier * Time.deltaTime;
                }
            }
        }
    }

    private void CheckGrounded()
    {
        if (Physics.SphereCast(playerTransform.position + (Vector3.up * groundCheckOffset), characterController.radius,
                Vector3.down, out RaycastHit hit,
                groundCheckOffset - characterController.radius + 1.5f * characterController.skinWidth))
        {
            isGrounded = true;
            couldFall = false;
            // if (hit.collider.gameObject.CompareTag("Ground"))
            // {
            //     
            //     isGrounded = true;
            //     couldFall = false;
            // }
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
        {
            canStop = true;
        }
        else if (animator.velocity.magnitude < 3.5f)
        {
            canStop = false;
        }

        if (canStop && moveInput is { x: 0, y: 0 })
        {
            currentFootCycle = Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, 1f);
            if (currentFootCycle >= 0f && currentFootCycle < 0.5f)
            {
                animator.SetTrigger("StopRight");
            }
            else if (currentFootCycle >= 0.5f && currentFootCycle < 1f)
            {
                animator.SetTrigger("StopLeft");
            }
            canStop = false;
        }
    }


    #region Public Interface

    public float GetWalkSpeed() => walkSpeed;

    public float GetRunSpeed() => runSpeed;

    public Vector3 GetPlayerMovement() => playerMovement;

    public Vector2 GetMoveInput() => moveInput;

    // Public method to trigger dodge effects (can be called by other scripts like Combat Controller)
    public void PlayDodgeEffects()
    {
        // 1. Trigger Motion Blur
        if (radialBlur != null)
        {
            radialBlur.amount.value = dodgeBlurAmount;
        }

        // 2. Trigger Trail Effect
        StartCoroutine(TriggerTrailEffect());
    }

    #endregion


    #region Player Input

    public void GetMoveInput(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    public void GetRunInput(InputAction.CallbackContext ctx)
    {
        if (ctx.interaction is HoldInteraction)
        {
            isRunPressed = ctx.ReadValueAsButton();
        }
        else if (ctx.interaction is TapInteraction)
        {
            // Trigger Roll and Effects
            if (isGrounded && armState == ArmState.Normal)
            {
                animator.SetTrigger("Roll");

                // Call the helper method to play effects
                PlayDodgeEffects();
            }
        }
    }

    public void GetCrouchInput(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            isCrouchPressed = !isCrouchPressed;
        }
    }
    public void GetEquipInput(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            //isEquipPressed = !isEquipPressed;
        }
    }
    public void GetJumpInput(InputAction.CallbackContext ctx)
    {
        isJumpPressed = ctx.ReadValueAsButton();
    }

    public void ForceResetToIdle()
    {
        moveInput = Vector2.zero;
        playerMovement = Vector3.zero;
        isRunPressed = false;
        isCrouchPressed = false;
        isJumpPressed = false;
        isLanding = false;
        couldFall = false;
        playerPosture = PlayerPosture.Stand;
        locomotionState = LocomotionState.Idle;
        verticalVelocity = 0f;
        footTween = 0f;
        landingThreshold = standThreshold;

        if (animator != null)
        {
            animator.SetFloat(postureHash, standThreshold);
            animator.SetFloat(moveSpeedHash, 0f);
            animator.SetFloat(turnSpeedHash, 0f);
            animator.SetFloat(verticalSpeedHash, 0f);
            animator.SetFloat(jumpTypeHash, 0f);
        }
    }

    #endregion
}
