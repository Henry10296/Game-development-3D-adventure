
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Climbing
{
    [RequireComponent(typeof(InputCharacterController))]
    [RequireComponent(typeof(MovementCharacterController))]
    [RequireComponent(typeof(AnimationCharacterController))]
    [RequireComponent(typeof(DetectionCharacterController))]
    //[RequireComponent(typeof(CameraController))]
    [RequireComponent(typeof(VaultingController))]

    public class ThirdPersonController : MonoBehaviour
    {
        [HideInInspector] public InputCharacterController characterInput;
        [HideInInspector] public MovementCharacterController characterMovement;
        [HideInInspector] public AnimationCharacterController characterAnimation;
        [HideInInspector] public DetectionCharacterController characterDetection;
        [HideInInspector] public VaultingController vaultingController;
        [HideInInspector] public bool isGrounded = false;
        [HideInInspector] public bool allowMovement = true;
        [HideInInspector] public bool onAir = false;
        [HideInInspector] public bool isJumping = false;
        [HideInInspector] public bool inSlope = false;
        [HideInInspector] public bool isVaulting = false;
        [HideInInspector] public bool dummy = false;

        [Header("Cameras")]
        //public CameraController cameraController;
        public Transform mainCamera;

        [Header("Step Settings")]
        [Range(0, 10.0f)] public float stepHeight = 0.8f;
        public float stepVelocity = 0.2f;

        [Header("Colliders")]
        public CapsuleCollider normalCapsuleCollider;
        public CapsuleCollider slidingCapsuleCollider;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip[] footstepClips;
        [SerializeField, Range(0f, 1f)] private float jumpVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float footstepVolume = 0.8f;
        [SerializeField] private float footstepIntervalWalk = 0.5f;
        [SerializeField] private float footstepIntervalRun = 0.35f;
        [SerializeField] private float footstepMoveThreshold = 0.1f;

        private float turnSmoothTime = 0.1f;
        private float turnSmoothVelocity;
        private float targetAngle = 0f;
        private float footstepTimer = 0f;
        private bool lastJumpPressed = false;

        private void Awake()
        {
            characterInput = GetComponent<InputCharacterController>();
            characterMovement = GetComponent<MovementCharacterController>();
            characterAnimation = GetComponent<AnimationCharacterController>();
            characterDetection = GetComponent<DetectionCharacterController>();
            vaultingController = GetComponent<VaultingController>();

            //if (cameraController == null)
               
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null)
                {
                    audioSource = gameObject.AddComponent<AudioSource>();
                    audioSource.playOnAwake = false;
                }
            }
        }

        private void Start()
        {
            if (!mainCamera && Camera.main)
            {
                mainCamera = Camera.main.transform;
            }
            characterMovement.OnLanded += characterAnimation.Land;
            characterMovement.OnFall += characterAnimation.Fall;
        }

        void Update()
        {
            //Detect if Player is on Ground
            isGrounded = OnGround();

            //Get Input if controller and movement are not disabled
            if (!dummy && allowMovement)
            {
                AddMovementInput(characterInput.movement);

                //Detects if Joystick is being pushed hard
                if (characterInput.run && characterInput.movement.magnitude > 0.5f)
                {
                    ToggleRun();
                }
                else if (!characterInput.run)
                {
                    ToggleWalk();
                }
            }

            UpdateJumpAudio();
            UpdateFootstepAudio();
        }

        private void FixedUpdate()
        {
            if (dummy || !allowMovement)
                return;

            if (!characterMovement || !characterMovement.rb || characterMovement.rb.isKinematic)
                return;

            //Rotate in FixedUpdate to stay in sync with Rigidbody movement
            float angle = Mathf.SmoothDampAngle(characterMovement.rb.rotation.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            characterMovement.rb.MoveRotation(Quaternion.Euler(0f, angle, 0f));
        }

        private bool OnGround()
        {
            return characterDetection.IsGrounded(stepHeight);
        }

        public void AddMovementInput(Vector2 direction)
        {
            Vector3 translation = Vector3.zero;

            translation = GroundMovement(direction);

            characterMovement.SetVelocity(Vector3.ClampMagnitude(translation, 1.0f));
        }

        Vector3 GroundMovement(Vector2 input)
        {
            //Gets direction of movement relative to the camera rotation (XZ plane)
            Vector3 cameraForwardProjection = mainCamera
                ? new Vector3(mainCamera.forward.x, 0f, mainCamera.forward.z).normalized
                : new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
            Vector3 cameraRight = mainCamera ? mainCamera.right : transform.right;
            Vector3 translation = cameraForwardProjection * input.y + cameraRight * input.x;
            translation.y = 0;

            //Detects if player is moving to any direction
            if (translation.magnitude > 0)
            {
                RotatePlayer(translation);
                characterAnimation.animator.SetBool("Released", false);
            }
            else
            {
                ToggleWalk();
                characterAnimation.animator.SetBool("Released", true);
            }

            return translation;
        }

        public void RotatePlayer(Vector3 direction)
        {
            //Rotate Mesh to Movement (direction is already camera-relative)
            targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }
        public Quaternion RotateToCameraDirection(Vector3 direction)
        {
            //Get direction with camera rotation
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCamera.eulerAngles.y;

            //Rotate Mesh to Movement
            return Quaternion.Euler(0f, targetAngle, 0f);
        }

        public void ResetMovement()
        {
            characterMovement.ResetSpeed();
        }

        public void ForceResetToIdle()
        {
            if (characterInput != null)
            {
                characterInput.movement = Vector2.zero;
                characterInput.run = false;
                characterInput.jump = false;
                characterInput.drop = false;
            }

            isVaulting = false;
            isJumping = false;
            onAir = false;
            inSlope = false;
            allowMovement = true;
            dummy = false;
            targetAngle = 0f;
            turnSmoothVelocity = 0f;

            if (characterMovement != null)
            {
                characterMovement.stopMotion = false;
                characterMovement.limitMovement = false;
                characterMovement.SetCurrentState(MovementState.Walking);
                characterMovement.ResetSpeed();
                characterMovement.SetVelocity(Vector3.zero);
                characterMovement.EnableFeetIK();
                if (characterMovement.rb != null)
                {
                    characterMovement.rb.linearVelocity = Vector3.zero;
                    characterMovement.rb.angularVelocity = Vector3.zero;
                    characterMovement.rb.isKinematic = false;
                }
            }

            if (characterAnimation != null && characterAnimation.animator != null)
                ResetAnimatorParameters(characterAnimation.animator);
        }

        public void ToggleRun()
        {
            if (characterMovement.GetState() != MovementState.Running)
            {
                characterMovement.SetCurrentState(MovementState.Running);
                characterMovement.curSpeed = characterMovement.RunSpeed;
                characterAnimation.animator.SetBool("Run", true);
            }
        }
        public void ToggleWalk()
        {
            if (characterMovement.GetState() != MovementState.Walking)
            {
                characterMovement.SetCurrentState(MovementState.Walking);
                characterMovement.curSpeed = characterMovement.walkSpeed;
                characterAnimation.animator.SetBool("Run", false);
            }
        }


        public float GetCurrentVelocity()
        {
            return characterMovement.GetVelocity().magnitude;
        }

        public void DisableController()
        {
            characterMovement.SetKinematic(true);
            characterMovement.enableFeetIK = false;
            dummy = true;
            allowMovement = false;
        }
        public void EnableController()
        {
            characterMovement.SetKinematic(false);
            characterMovement.EnableFeetIK();
            characterMovement.ApplyGravity();
            characterMovement.stopMotion = false;
            dummy = false; 
            allowMovement = true;
        }

        private void UpdateJumpAudio()
        {
            if (characterInput == null)
                return;

            bool jumpPressed = characterInput.jump;
            if (jumpPressed && !lastJumpPressed)
            {
                PlayJumpSound();
            }
            lastJumpPressed = jumpPressed;
        }

        private void UpdateFootstepAudio()
        {
            if (footstepClips == null || footstepClips.Length == 0)
                return;
            if (characterMovement == null || characterInput == null)
                return;

            bool canPlay = allowMovement && !dummy && isGrounded && !isJumping && !onAir && !isVaulting;
            bool hasMoveInput = characterInput.movement.sqrMagnitude > footstepMoveThreshold * footstepMoveThreshold;
            if (!canPlay || !hasMoveInput)
            {
                footstepTimer = 0f;
                return;
            }

            float interval = characterMovement.GetState() == MovementState.Running ? footstepIntervalRun : footstepIntervalWalk;
            if (interval <= 0f)
                return;

            footstepTimer += Time.deltaTime;
            if (footstepTimer >= interval)
            {
                PlayFootstepSound();
                footstepTimer = 0f;
            }
        }

        private void PlayJumpSound()
        {
            if (audioSource == null || jumpClip == null)
                return;

            audioSource.PlayOneShot(jumpClip, jumpVolume);
        }

        private void PlayFootstepSound()
        {
            if (audioSource == null || footstepClips == null || footstepClips.Length == 0)
                return;

            int index = UnityEngine.Random.Range(0, footstepClips.Length);
            AudioClip clip = footstepClips[index];
            if (clip == null)
                return;

            audioSource.PlayOneShot(clip, footstepVolume);
        }

        private void ResetAnimatorParameters(Animator target)
        {
            if (target == null)
                return;

            bool hasAnimSpeed = false;
            bool hasReleased = false;
            int animSpeedHash = Animator.StringToHash("AnimSpeed");
            int releasedHash = Animator.StringToHash("Released");

            foreach (var param in target.parameters)
            {
                switch (param.type)
                {
                    case AnimatorControllerParameterType.Float:
                        target.SetFloat(param.nameHash, 0f);
                        break;
                    case AnimatorControllerParameterType.Int:
                        target.SetInteger(param.nameHash, 0);
                        break;
                    case AnimatorControllerParameterType.Bool:
                        target.SetBool(param.nameHash, false);
                        break;
                    case AnimatorControllerParameterType.Trigger:
                        target.ResetTrigger(param.nameHash);
                        break;
                }

                if (param.nameHash == animSpeedHash)
                    hasAnimSpeed = true;
                if (param.nameHash == releasedHash)
                    hasReleased = true;
            }

            target.speed = 1f;
            if (hasAnimSpeed)
                target.SetFloat(animSpeedHash, 1f);
            if (hasReleased)
                target.SetBool(releasedHash, true);
        }
    }
}
