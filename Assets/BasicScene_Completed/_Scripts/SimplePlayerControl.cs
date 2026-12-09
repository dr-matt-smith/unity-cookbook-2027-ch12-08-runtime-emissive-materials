using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SimplePlayerControl : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float turnSpeed = 120f;

    private CharacterController controller;
    private InputAction moveAction;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Player/Move");
    }

    void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        // A/D (left/right) turn, W/S (up/down) move forward/back
        transform.Rotate(0, input.x * turnSpeed * Time.deltaTime, 0);
        Vector3 velocity = transform.forward * input.y * moveSpeed;

        // simple gravity so the player stays on the floor
        if (controller.isGrounded) {
            verticalVelocity = -1f;
        } else {
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
        }
        
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}