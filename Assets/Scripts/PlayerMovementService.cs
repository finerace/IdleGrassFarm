using System;
using UnityEngine;

public class PlayerMovementService : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Transform playerTransform;
    
    [Space]
    
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float damping = 0.1f;
    [SerializeField] private float gravity = 9.81f;

    public Vector3 CurrentVelocity => currentVelocity;
    
    private Vector3 currentVelocity;
    private Vector3 velocityDamp;
    private float rotationY;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleMovement();
        void HandleMovement()
        {
            var input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            
            var moveDirection = playerTransform.TransformDirection(new Vector3(input.x, 0f, input.y));
            var targetVelocity = moveDirection * moveSpeed;

            currentVelocity = Vector3.SmoothDamp(currentVelocity, targetVelocity, ref velocityDamp, damping);
            
            var gravityDirection = Vector3.down * gravity;
            characterController.Move((gravityDirection + currentVelocity) * Time.deltaTime);
        }

        HandleRotation();
        void HandleRotation()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            rotationY += mouseX;
            playerTransform.rotation = Quaternion.Euler(0f, rotationY, 0f);
        }
    }
}