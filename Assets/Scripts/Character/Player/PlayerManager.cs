using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GS
{
    public class PlayerManager : CharacterManager
    {
        [HideInInspector] public PlayerLocomotionManager playerLocomotionManager;
        [HideInInspector] public PlayerAnimatorManager playerAnimatorManager;
        [HideInInspector] public CharacterManager characterManager;
        [HideInInspector] public CharacterExtraManager characterExtraManager;
        [HideInInspector] public PlayerStatsManager playerStatsManager;

        protected override void Awake()
        {
            base.Awake();
            playerLocomotionManager = GetComponent<PlayerLocomotionManager>();
            playerAnimatorManager = GetComponent<PlayerAnimatorManager>();
            characterManager = GetComponent<CharacterManager>();    
            characterExtraManager = GetComponent<CharacterExtraManager>();
            playerStatsManager = GetComponent<PlayerStatsManager>();
            if (playerLocomotionManager == null)
            {
                Debug.LogError("PlayerLocomotionManager not found on this GameObject!");
            }
        }

        private void Start()
        {
            // Set the player reference in PlayerCamera
            if (PlayerCamera.instance != null)
            {
                PlayerCamera.instance.player = this;
                Debug.Log("PlayerCamera instance's player is set to PlayerManager.");
            }
            else
            {
                Debug.LogError("PlayerCamera instance is null! Ensure it exists in the scene.");
            }

            if(PlayerInputManager.instance != null)
            {
                PlayerInputManager.instance.player = this;
                //Debug.Log("PlayerInputManager instance's player is set to PlayerManager.");
            }
            else
            {
                Debug.LogError("PlayerInputManager instance is null! Ensure it exists in the scene.");
            }

            if(PlayerUIManager.instance != null)
            {
                characterExtraManager.OnStaminaChanged += PlayerUIManager.instance.playerUIHudManager.SetNewStaminaValue;

                // This will be moved when saving and loading is added

                //characterExtraManager.OnMaxStaminaChanged = playerStatsManager.CalculateStaminaBasedOnEnduranceLevel(CharacterExtraManager.);

            }
            else
            {
              //  Debug.LogError("PlayerInputManager instance is null! Ensure it exists in the scene.");
            }
        }

        protected override void Update()
        {
            base.Update();
            playerLocomotionManager?.HandleAllMovement();
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();

            if (PlayerCamera.instance != null)
            {
                PlayerCamera.instance.HandleAllCameraActions();
            }
        }
    }
}

