// Created using this FPS Movement tutorial: https://youtu.be/rJqP5EesxLk?si=gLT-sIydhkOdjxJQ
// Added some code to work with other scripts
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool isGrounded;
    public float speed = 5f;
    public float gravity = -9.8f;
    public float jumpHeight = 3f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        isGrounded = controller.isGrounded;
    }

    public void ProcessMove(Vector2 input)
    {
        Vector3 moveDirection = Vector3.zero;
        moveDirection.x = input.x;
        moveDirection.z = input.y;
        controller.Move(transform.TransformDirection(moveDirection) * speed * Time.deltaTime);

        playerVelocity.y += gravity * Time.deltaTime;

        if (isGrounded && playerVelocity.y < 0)
            playerVelocity.y = -2f;

        controller.Move(playerVelocity * Time.deltaTime);
    }

    public void Jump()
    {
        if (isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        }
    }

    public void Bounce(float bounceHeight)
    {
        playerVelocity.y = Mathf.Sqrt(bounceHeight * -3.0f * gravity);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Handle disappearing platforms
        if (hit.collider.TryGetComponent<DisappearingPlatform>(out var platform))
        {
            // Make sure we are stepping on top, not brushing the side
            if (Vector3.Dot(hit.normal, Vector3.up) > 0.5f)
            {
                platform.Trigger();
            }
        }
    }
}
