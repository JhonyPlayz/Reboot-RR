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
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxLookAngle = 80f;

    private Rigidbody rigidbody;
    private Vector2 moveInput;
    private Vector2 lookDir;
    private float verticalRotation = 0f;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleCameraLook();
    }

    void FixedUpdate()
    {
        float currentRate = (moveInput.sqrMagnitude > 0.01f) ? acceleration : deceleration;
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        Vector3 targetVelocity = transform.TransformDirection(moveDirection) * playerSpeed;

        Vector3 currentVelocity = rigidbody.linearVelocity;
        Vector3 smoothedVelocity = Vector3.Lerp(
            currentVelocity,
            new Vector3(targetVelocity.x, currentVelocity.y, targetVelocity.z),
            currentRate * Time.fixedDeltaTime
        );

        rigidbody.linearVelocity = smoothedVelocity;
    }

    private void HandleCameraLook()
    {
        if (cameraTransform == null) return;


        float mouseX = lookDir.x * mouseSensitivity;
        float mouseY = lookDir.y * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            rigidbody.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
        }
    }

    public void Look(InputAction.CallbackContext context)
    {
        lookDir = context.ReadValue<Vector2>();
    }
}