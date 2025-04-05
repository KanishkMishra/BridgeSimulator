using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class KeyboardMouseMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Speed of movement
    public float rotationSpeed = 200f; // Speed of rotation
    public float jumpForce = 5f; // Force applied for jumping
    public bool allowJump = true; // Enable or disable jumping
    public LayerMask groundLayer; // Layer to check for ground

    private Rigidbody _rigidbody;
    private bool _isGrounded;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Handle rotation using the mouse
        RotateCharacter();

        // Handle movement using WASD/Arrow keys
        MoveCharacter();

        // Handle jumping
        if (allowJump && Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        // Check if the player is on the ground
        _isGrounded = IsGrounded();
    }

    private void MoveCharacter()
    {
        float horizontal = Input.GetAxis("Horizontal"); // A/D or Left/Right arrow
        float vertical = Input.GetAxis("Vertical"); // W/S or Up/Down arrow

        // Move the character relative to its forward direction
        Vector3 moveDirection = transform.forward * vertical + transform.right * horizontal;
        moveDirection.y = 0; // Prevent vertical movement from input

        _rigidbody.MovePosition(_rigidbody.position + moveDirection * moveSpeed * Time.deltaTime);
    }

    private void RotateCharacter()
    {
        float mouseX = Input.GetAxis("Mouse X"); // Mouse movement for horizontal rotation
        float rotation = mouseX * rotationSpeed * Time.deltaTime;

        transform.Rotate(0, rotation, 0);
    }

    private void Jump()
    {
        if (_isGrounded)
        {
            _rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private bool IsGrounded()
    {
        // Perform a ground check using a raycast
        return Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayer);
    }
}
