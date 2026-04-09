using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public float moveSpeed, smoothTime, rotationSpeed;
    private Vector2 moveVector, lookVector;

    private Vector3 dampVelocity;
    private float currentXRotation = 0f;
    private Vector3 currentWorldPosition;

    private void Start()
    {
        currentWorldPosition = transform.position;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookVector = context.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(moveVector.x, 0, moveVector.y) * moveSpeed;
        Vector3 worldMovement = transform.TransformDirection(movement);
        worldMovement.y = 0;
        
        currentWorldPosition = Vector3.SmoothDamp(currentWorldPosition, currentWorldPosition + worldMovement, ref dampVelocity, smoothTime);
        transform.position = currentWorldPosition;

        // Update rotation tracking
        currentXRotation += lookVector.y * -1 * rotationSpeed;
        currentXRotation = Mathf.Clamp(currentXRotation, -25, 20);
    
        float yRotation = lookVector.x * rotationSpeed;
    
        transform.rotation = Quaternion.Euler(currentXRotation, transform.rotation.eulerAngles.y + yRotation, 0);
    }
}
