using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS
{
    public class StaminaWheel : MonoBehaviour
    {
        public float stamina;
        public static StaminaWheel instance;  // Singleton reference

        [SerializeField] public float maxStamina = 100f;
        [SerializeField] private Image greenWheel;
        [SerializeField] private Image redWheel;

        private bool staminaExhausted;
        public Canvas staminaCanvas; // Reference to the canvas or parent object containing the wheel

        private PlayerInputManager inputManager;
        CharacterManager characterManager;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;  // Assign the singleton instance
            }
            else
            {
                Destroy(gameObject);  // Prevent duplicates
            }
        }

        void Start()
        {
            stamina = maxStamina;
            staminaCanvas = GetComponentInParent<Canvas>(); // Assume the wheel is part of a canvas
            staminaCanvas.enabled = false; // Start with the wheel hidden
            inputManager = PlayerInputManager.instance;
            characterManager = GetComponentInParent<CharacterManager>(); // Corrected this line
        }

        void Update()
        {
            // Always show the stamina wheel when recharging, even if not sprinting
            if (!staminaExhausted || stamina < maxStamina)
            {
                staminaCanvas.enabled = true;  // Show stamina wheel when it's recharging or active
            }

            // Check if the sprint input is active and stamina is not exhausted
            if (inputManager.SprintInput && !staminaExhausted)
            {
                if (stamina > 0)
                {
                    stamina -= 20 * Time.deltaTime; // Decrease stamina while sprinting
                }
                else
                {
                    stamina = 0; // Ensure stamina doesn't go negative
                    staminaExhausted = true;
                    inputManager.DisableSprinting(); // Stop sprinting when stamina is exhausted
                    greenWheel.enabled = false;  // Hide the green wheel when exhausted
                }

                redWheel.fillAmount = (stamina / maxStamina + 0.07f); // Update red wheel
            }
            else
            {
                if (stamina < maxStamina)
                {
                    stamina += 40 * Time.deltaTime; // Recharge stamina when not sprinting
                }

                // Ensure stamina doesn't exceed max value
                if (stamina > maxStamina)
                {
                    stamina = maxStamina;
                }

                redWheel.fillAmount = (stamina / maxStamina); // Update red wheel based on stamina level
            }

            greenWheel.fillAmount = (stamina / maxStamina); // Update green wheel based on stamina level

            // Hide the stamina wheel once it's fully recharged and not sprinting
            if (stamina >= maxStamina && !inputManager.SprintInput)
            {
                staminaCanvas.enabled = false; // Hide stamina wheel if stamina is full and not sprinting
            }

            // Re-enable sprinting when stamina is full and not exhausted
            if (stamina >= maxStamina && staminaExhausted)
            {
                staminaExhausted = false;
                inputManager.EnableSprinting(); // Allow sprinting again
                greenWheel.enabled = true;  // Show the green wheel when re-enabled
            }
        }
    }
}
