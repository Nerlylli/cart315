using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    // Audio
    public float speed = 5f;
    public AudioSource movementSound;

    // Camera
    public Camera playerCamera;
    public float lookSpeed = 2f;
    public float lookXLimit = 45f;

    // Normal movement
    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float jumpPower = 7f;
    public float gravity = 10f;
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 3f;

    // Flying
    [Header("Flying")]
    public float flySpeed = 10f;
    public float flySprintSpeed = 20f;

    // Private variables
    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private CharacterController characterController;

    private bool canMove = true;
    private bool isFlying = false;

    void Start()
    {
        characterController = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Toggle flying with F
        if (Input.GetKeyDown(KeyCode.F))
        {
            isFlying = !isFlying;
            moveDirection = Vector3.zero;
        }

        // Camera movement
        if (canMove)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

            playerCamera.transform.localRotation =
                Quaternion.Euler(rotationX, 0, 0);

            transform.rotation *= Quaternion.Euler(
                0,
                Input.GetAxis("Mouse X") * lookSpeed,
                0
            );
        }

        // Flying
        if (isFlying)
        {
            Fly();
        }
        else
        {
            // Normal movement
            Vector3 forward = transform.TransformDirection(Vector3.forward);
            Vector3 right = transform.TransformDirection(Vector3.right);

            bool isRunning = Input.GetKey(KeyCode.LeftShift);

            float curSpeedX = canMove
                ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Vertical")
                : 0;

            float curSpeedY = canMove
                ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Horizontal")
                : 0;

            float movementDirectionY = moveDirection.y;

            moveDirection = (forward * curSpeedX) + (right * curSpeedY);

            if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
            {
                moveDirection.y = jumpPower;
            }
            else
            {
                moveDirection.y = movementDirectionY;
            }

            if (!characterController.isGrounded)
            {
                moveDirection.y -= gravity * Time.deltaTime;
            }

            // Crouching
            if (Input.GetKey(KeyCode.R) && canMove)
            {
                characterController.height = crouchHeight;
                walkSpeed = crouchSpeed;
                runSpeed = crouchSpeed;
            }
            else
            {
                characterController.height = defaultHeight;
                walkSpeed = 6f;
                runSpeed = 12f;
            }

            characterController.Move(moveDirection * Time.deltaTime);
        }

        // Movement audio
        bool isMoving =
            Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f ||
            Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f;

        if (!isFlying && isMoving)
        {
            if (movementSound != null && !movementSound.isPlaying)
                movementSound.Play();
        }
        else
        {
            if (movementSound != null && movementSound.isPlaying)
                movementSound.Stop();
        }
    }

    // Flying method
    void Fly()
    {
        float currentFlySpeed = Input.GetKey(KeyCode.LeftShift)
            ? flySprintSpeed
            : flySpeed;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 flyDirection =
            transform.forward * z +
            transform.right * x;

        if (Input.GetKey(KeyCode.Space))
            flyDirection += Vector3.up;

        if (Input.GetKey(KeyCode.LeftControl))
            flyDirection += Vector3.down;

        characterController.Move(
            flyDirection.normalized * currentFlySpeed * Time.deltaTime
        );
    }
}
