using UnityEngine;

namespace IdyllicFantasyNature
{
    public class PlayerMovement : MonoBehaviour
    {
        [Range(1f, 20f)]
        [SerializeField] private float _movementSpeed;
        [Tooltip("Run multiplier of the movement speed")]
        [Range(1f, 20f)]
        [SerializeField] private float _runMultiplier;
        [SerializeField] private float _gravity = -9.81f;
        [Range(1f, 20f)]
        [SerializeField] private float _jumpHeight;

        private CharacterController characterController;
        private Vector3 _controllerVelocity;

        public Animator animator;
        

        void Start()
        {
            characterController = GetComponent<CharacterController>();
        }

        void Update()
        {
            // Stops the y velocity when player is on the ground and the velocity has reached 0
            if (characterController.isGrounded && _controllerVelocity.y < 0)
            {
                _controllerVelocity.y = 0;
            }

            // Get the movement input
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");

            // Compute movement direction
            Vector3 movement = new Vector3(moveX, 0, moveZ).normalized;

            // Update animator speed parameter
            if (movement.magnitude > 0.1f)
            {
                animator.SetFloat("Speed", Input.GetKey(KeyCode.LeftShift) ? 1f : 0.5f);

                // Align the player's model to face the movement direction
                Quaternion targetRotation = Quaternion.LookRotation(movement);
                
            }
            else
            {
                animator.SetFloat("Speed", 0f);
            }

            // Move the character controller
            Vector3 moveDirection = transform.TransformDirection(movement);
            characterController.Move(moveDirection * _movementSpeed * Time.deltaTime);

            // Apply gravity to the y-axis
            _controllerVelocity.y += _gravity * Time.deltaTime;

            // Move the controller on the y-axis
            characterController.Move(_controllerVelocity * Time.deltaTime);

            // Jumping logic
            if (Input.GetButton("Jump") && characterController.isGrounded)
            {
                _controllerVelocity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
            }

            // Running logic
            if (Input.GetKey(KeyCode.LeftShift))
            {
                characterController.Move(moveDirection * Time.deltaTime * _runMultiplier);
            }
        }
    }
}
