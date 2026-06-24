using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace GS
{
    public class CharacterManager : MonoBehaviour
    {
        public CharacterController characterController { get; private set; }
        [HideInInspector] public Animator animator;

        [Header("Flags")]
        public bool isPerformingAction = false;
        public bool applyRootMotion = false;
        public bool canRotate = true;
        public bool canMove = true;
        public bool isSprinting = false;
        public bool isJumping = false;
        public bool isGrounded = true;


        protected virtual void Awake()
        {
            DontDestroyOnLoad(this);
            characterController = GetComponent<CharacterController>();
            animator = GetComponent<Animator>();
        }

        protected virtual void Update()
        {
            animator.SetBool("isGrounded", isGrounded);
        } 

        protected virtual void LateUpdate()
        {

        }
        
    }
 

}

