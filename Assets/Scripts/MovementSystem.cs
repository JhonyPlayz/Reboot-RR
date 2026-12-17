using UnityEngine;
using UnityEngine.InputSystem;

public class MovementSystem : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float playerSpeed = 5f;
    [SerializeField] private float jumpHeight = 5f;
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float deceleration = 10f;

    [Header("Camera Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float maxLookAngle = 80f;


    [Header("Animation")]

    [SerializeField] private Animator animator;
    private Rigidbody rb;
    private Vector2 moveInput;
    private Vector2 lookDelta;
    private float yaw;
    private float verticalRotation;
    
    private float rayDistance = 0.05f;
    private bool grounded;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        yaw = transform.eulerAngles.y;
        
    }
    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        HandleCameraLook();
        lookDelta = Vector2.zero;
    }

    void FixedUpdate()
    {
        // Calculate the current rate of acceleration or deceleration based on player input
        float currentRate = (moveInput.sqrMagnitude > 0.01f) ? acceleration : deceleration;
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        Vector3 targetVelocity = transform.TransformDirection(moveDirection) * playerSpeed;
        RaycastHit hit;
        if(Physics.Raycast(transform.position, transform.TransformDirection(Vector3.down), out hit, rayDistance))
        {
            grounded = true;
            animator.SetBool("IsMidAir", false);
            animator.SetBool("IsJumping", false);
        }
        else
        {
            grounded = false;
            animator.SetBool("IsMidAir", true);
        }
        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 smoothedVelocity = Vector3.Lerp(currentVelocity,new Vector3(targetVelocity.x, currentVelocity.y, targetVelocity.z),currentRate * Time.fixedDeltaTime);
        rb.linearVelocity = smoothedVelocity;
        rb.MoveRotation(Quaternion.Euler(0f, yaw, 0f));
    }

    private void HandleCameraLook()
    {
        if (cameraTransform == null) return;

        yaw += lookDelta.x * mouseSensitivity;
        verticalRotation -= lookDelta.y * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    public void Move(InputAction.CallbackContext context)
    {
        // Read the movement input and update the animator based on whether the player is moving
        moveInput = context.ReadValue<Vector2>();
        if (context.performed)
        {
            animator.SetBool("IsMoving", true);
        }
        else
        {
            animator.SetBool("IsMoving", false);
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && grounded == true)
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
            animator.SetBool("IsJumping", true);
        }
    }

    public void Look(InputAction.CallbackContext context)
    {
        if (context.canceled)
        {
            lookDelta = Vector2.zero;
            return;
        }

        lookDelta += context.ReadValue<Vector2>();
    }
}