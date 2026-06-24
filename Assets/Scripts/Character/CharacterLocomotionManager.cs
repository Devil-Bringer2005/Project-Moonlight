using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace GS
{
    public class CharacterLocomotionManager : MonoBehaviour
    {
        CharacterManager character;

        [Header("Ground checks and jumping")]
        [SerializeField] protected float gravityForce = -5.55f;
        [SerializeField] float groundCheckSphereradius = 1.0f;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] protected Vector3 yVelocity; // the force at which our character is pushed or pulled (Jumping and Falling)
        [SerializeField] protected float groundYVelocity = -20f; // force at which character is sticking to the ground while they are grounded
        [SerializeField] protected float fallStartYvelocity = -5f;// force at which character begins to fall (increses as they fall)
        protected bool fallingVelocityHasBeenSet = false;
        protected float inAirTimer = 0f;
        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
        }
        protected virtual void Update()
        {
            HandleGroundCheck();

            if (character.isGrounded)
            {   
                //If we are not attempting to jump or move upward
                if(yVelocity.y < 0)
                {
                    inAirTimer = 0;
                    fallingVelocityHasBeenSet = false;
                    yVelocity.y = groundYVelocity;
                }
                
            }
            else
            {
                if (!character.isJumping && !fallingVelocityHasBeenSet)
                {
                    fallingVelocityHasBeenSet = true;
                    yVelocity.y = fallStartYvelocity;
                }

                inAirTimer = inAirTimer + Time.deltaTime;
                character.animator.SetFloat("inAirTimer", inAirTimer);

                yVelocity.y += gravityForce * Time.deltaTime;
                character.characterController.Move(yVelocity * Time.deltaTime);
            
            }


            character.characterController.Move(yVelocity * Time.deltaTime);
        }

        protected void HandleGroundCheck()
        {
            character.isGrounded = Physics.CheckSphere(character.transform.position, groundCheckSphereradius, groundLayer);
        }

        protected void OnDrawGizmosSelected()
        {
            Gizmos.DrawSphere(character.transform.position, groundCheckSphereradius);
        }
    }

}
