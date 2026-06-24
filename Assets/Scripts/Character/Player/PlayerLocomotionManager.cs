using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GS
{
    public class PlayerLocomotionManager : CharacterLocomotionManager
    {
        PlayerManager player;

        [HideInInspector] public float verticalMovement;
        [HideInInspector] public float horizontalMovement;
        public float moveAmount;

        [Header("Movement Settings")]
        private Vector3 moveDirection;
        private Vector3 targetRotationDirection;
        
        [SerializeField] float walkingSpeed = 2;
        [SerializeField] float runningSpeed = 5;
        [SerializeField] float sprintingSpeed = 20f;
        [SerializeField] float rotationSpeed = 15;

        [Header("Dodge Settings")]
        private Vector3 rollDirection;
        [SerializeField] float baseRollForce = 5f;
        [SerializeField] float sprintRollMultiplier = 1.5f; // Multiplier for sprinting momentum

        [Header("Jump Setiings")]
        [SerializeField] float JumpHeight = 4f;
        private Vector3 jumpDirection;

        protected override void Awake()
        {
            base.Awake();
            player = GetComponent<PlayerManager>();
        }

        public void HandleAllMovement()
        {
            HandleGroundedMovement();
            HandleRotation();
            HandleJumpingMovement();


        }

        private void GetVerticalAndHorizontalInputs()
        {
            verticalMovement = PlayerInputManager.instance.verticalInput;
            horizontalMovement = PlayerInputManager.instance.horizontalInput;
            moveAmount = PlayerInputManager.instance.moveAmount;
        }

        private void HandleGroundedMovement()
        {
            if (!player.canMove)
                return;

            GetVerticalAndHorizontalInputs();
            moveDirection = PlayerCamera.instance.transform.forward * verticalMovement +
                            PlayerCamera.instance.transform.right * horizontalMovement;
            moveDirection.Normalize();
            moveDirection.y = 0;

            float speed = player.characterManager.isSprinting ? sprintingSpeed :
                          (moveAmount > 0.5f ? runningSpeed : walkingSpeed);

            player.characterController.Move(moveDirection * speed * Time.deltaTime);
        }

        private void HandleJumpingMovement()
        {
            if (player.isJumping)
            {
                player.characterController.Move(jumpDirection * runningSpeed * Time.deltaTime);
            }
        }

        private void HandleRotation()
        {
            if (!player.canRotate)
                return;

            targetRotationDirection = PlayerCamera.instance.cameraObject.transform.forward * verticalMovement +
                                      PlayerCamera.instance.cameraObject.transform.right * horizontalMovement;
            targetRotationDirection.Normalize();
            targetRotationDirection.y = 0;

            if (targetRotationDirection == Vector3.zero)
                targetRotationDirection = transform.forward;

            Quaternion newRotation = Quaternion.LookRotation(targetRotationDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, newRotation, rotationSpeed * Time.deltaTime);
        }

        public void HandleSprinting(bool sprintInput)
        {
            if (player.isPerformingAction)
            {
                player.characterManager.isSprinting = false;
                return;
            }

            // Sprinting condition
            bool isSprinting = sprintInput && moveAmount >= 0.5f;

            player.characterManager.isSprinting = isSprinting;

            // Activate stamina wheel when sprinting or when stamina is recharging (even if not sprinting)
            if (isSprinting || (StaminaWheel.instance != null && StaminaWheel.instance.stamina < StaminaWheel.instance.maxStamina))
            {
                if (StaminaWheel.instance != null)
                {
                    StaminaWheel.instance.staminaCanvas.enabled = true;  // Show stamina wheel if sprinting or recharging
                }
            }
            else
            {
                // Deactivate stamina wheel when not sprinting and stamina is full
                if (StaminaWheel.instance != null && StaminaWheel.instance.stamina >= StaminaWheel.instance.maxStamina)
                {
                    StaminaWheel.instance.staminaCanvas.enabled = false;  // Hide stamina wheel when stamina is full and not sprinting
                }
            }
        }



        public void AttemptToPerformDodge()
        {
            if (player.isPerformingAction)
                return;

            if (PlayerInputManager.instance.moveAmount > 0)
            {
                rollDirection = PlayerCamera.instance.cameraObject.transform.forward * PlayerInputManager.instance.verticalInput +
                                PlayerCamera.instance.cameraObject.transform.right * PlayerInputManager.instance.horizontalInput;
                rollDirection.y = 0;
                rollDirection.Normalize();

                // Add sprint momentum to the roll direction
                float rollForce = baseRollForce;
                if (player.characterManager.isSprinting)
                {
                    rollForce *= sprintRollMultiplier;
                }

                player.characterController.Move(rollDirection * rollForce * Time.deltaTime);

                Quaternion playerRotation = Quaternion.LookRotation(rollDirection);
                player.transform.rotation = playerRotation;
                player.playerAnimatorManager.PlayTargetActionAnimation("Roll_Forward_01", true, true);
            }
            else
            {
                player.playerAnimatorManager.PlayTargetActionAnimation("Back_Step_01", true, true);
            }
        }
        public void AttemptToPerformJump()
        {
            if (player.isPerformingAction)
                return;
            
            if (player.isJumping)
                return;

            if (!player.isGrounded)
                return;

            // if we are two handing weapon play the two handed weapon animation or else play the one handed aniamtion (to do)

            player.playerAnimatorManager.PlayTargetActionAnimation("Jump", false);

            player.isJumping = true;

            jumpDirection = PlayerCamera.instance.cameraObject.transform.forward * PlayerInputManager.instance.verticalInput;
            jumpDirection += PlayerCamera.instance.cameraObject.transform.right * PlayerInputManager.instance.horizontalInput;

            jumpDirection.y = 0;


            if(jumpDirection != Vector3.zero)
            {
                if (player.isSprinting)
                {
                    jumpDirection *= 1;
                }

                else if (PlayerInputManager.instance.moveAmount > 0.5)
                {
                    jumpDirection *= 0.5f;
                }

                else if (PlayerInputManager.instance.moveAmount <= 0.5)
                {
                    jumpDirection *= 0.25f;
                }
            }
            
            
        }

        public void ApplyJumpingVelocity()
        {
            // Apply upward velocity
            yVelocity.y = Mathf.Sqrt(JumpHeight * -2 * gravityForce);

        }
    }
}


