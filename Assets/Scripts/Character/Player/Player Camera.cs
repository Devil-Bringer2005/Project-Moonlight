using System.Collections;
using System.Collections.Generic;
using GS;
using UnityEngine;
namespace GS
{
    public class PlayerCamera : MonoBehaviour
    {
        public static PlayerCamera instance;
        public PlayerManager player;
        public Camera cameraObject;
        [SerializeField] Transform cameraPivotTransform; 


        // Change these to tweak camera performance
        [Header("Camera Settings")]
        
        private float cameraSmoothSpeed = 1; // bigger the number,  the more time it takes for the camera to follow the player position
        [SerializeField] float leftAndRightRotationSpeed = 220f;
        [SerializeField] float upAndDownRotationSpeed = 220f;
        [SerializeField] float minimumPivot = -30; // Lowest point you are able to look down on 
        [SerializeField] float maximumPivot = 60;  // Highest point you are able to look up on
        [SerializeField] float cameraCollisionRadius = 0.2f;
        [SerializeField] LayerMask collideWithLayers;
        
        // Just displays the camera values
        [Header("Camera Values")]

        private Vector3 cameraVelocity;
        private Vector3 cameraObjectPosition; // Used for camera collision (Moves the camera object to this position)
        [SerializeField] float leftAndRightLookAngle;
        [SerializeField] float upAndDownLookAngle;
        private float cameraZPosition; // Values used for camera collisions
        private float targetCameraZPosition;  // Values used for camera collisions


        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        private void Start()
        {
            DontDestroyOnLoad(gameObject);
            cameraZPosition = cameraObject.transform.localPosition.z;
        }

        public void HandleAllCameraActions()
        {
           

            if (player != null)
            {
                // Follow the player
                HandleFollowTarget();
                // Rotate around the player
                HandleRotations();
                // Collide with the environment
                HandleCollisions();
            }

        }

        private void HandleFollowTarget()
        {
            Vector3 targetCameraPosition = Vector3.SmoothDamp(transform.position, player.transform.position, ref cameraVelocity, cameraSmoothSpeed * Time.deltaTime);
            transform.position = targetCameraPosition;
        }
        private void HandleRotations()
        {
            // If we are loacked in we force the rotation towards the target 
            //Else rotate normally


            // Normal Rotation
            // Rotate Left and right based on the horizontal movement of the camera inputs (Mouse input)
    
            leftAndRightLookAngle += (PlayerInputManager.instance.cameraHorizontalInput * leftAndRightRotationSpeed) * Time.deltaTime;

            // Rotate up and down based on the vertical movement of the camera inputs (Mouse input)

            upAndDownLookAngle -= (PlayerInputManager.instance.cameraVerticalInput * upAndDownRotationSpeed) * Time.deltaTime;

            // Clamp the up and down rotation between a minimumPivot and maximumPivot (Values) 
            upAndDownLookAngle = Mathf.Clamp(upAndDownLookAngle,minimumPivot, maximumPivot);




            Vector3 cameraRotation = Vector3.zero;
            Quaternion targetRotation;
            
            // Rotate this gameObject Left and Right  
            cameraRotation.y = leftAndRightLookAngle;
            targetRotation = Quaternion.Euler(cameraRotation);
            transform.rotation = targetRotation;

            // Rotate the Pivot gameobject up and down
            cameraRotation = Vector3.zero;
            cameraRotation.x = upAndDownLookAngle;
            targetRotation = Quaternion.Euler(cameraRotation);
            cameraPivotTransform.localRotation = targetRotation;

        }
        private void HandleCollisions()
        {
            targetCameraZPosition = cameraZPosition;


            RaycastHit hit;
            // DIrection for Collision check
            Vector3 direction = cameraObject.transform.position - cameraPivotTransform.position;
            direction.Normalize();
            
            // We check if there is an object  in front of our desired direction 
            if (Physics.SphereCast(cameraPivotTransform.position, cameraCollisionRadius, direction, out hit, Mathf.Abs(targetCameraZPosition), collideWithLayers))
            {   
                // If there is , we get our distance from it
                float distanceFromHitObject = Vector3.Distance(cameraPivotTransform.position, hit.point);
                // We equate our target z position to the following
                targetCameraZPosition = -(distanceFromHitObject - cameraCollisionRadius);    
            }

            // if our target position is less than our collision radius , we subtract our collision radius (making it snap back)
            
            if (Mathf.Abs(targetCameraZPosition) < cameraCollisionRadius)
            {
                targetCameraZPosition = -cameraCollisionRadius;
            }

            // We then apply our final position using a lerp over a time of 0.2f
            cameraObjectPosition.z = Mathf.Lerp(cameraObject.transform.localPosition.z, targetCameraZPosition, 0.5f);
            cameraObject.transform.localPosition = cameraObjectPosition;


        }


    }

}
