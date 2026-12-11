using UnityEngine;
using UnityEngine.InputSystem;

public class MovementFPS : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private Transform cameraOrientation;
    [SerializeField] private InputActionReference move, run, look, jump;

    [Header("MovementFPS")]
    [SerializeField] private Transform camera;
    [SerializeField] private LayerMask groundLayer;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float mouseSensibility = 0.08f;

    private Rigidbody rb;
    private Vector2 movementDirection;
    private float cameraIncline;
    private float cameraYaw;
    private bool isRunning;
    private bool isJumping;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void OnEnable()
    {
        if (move != null) move.action.Enable();
        if (look != null) look.action.Enable();
        if (run != null) run.action.Enable();
        if (jump != null) jump.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        if (move != null) move.action.Disable();
        if (look != null) look.action.Disable();
        if (run != null) run.action.Disable();
        if (jump != null) jump.action.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        movementDirection = move.action.ReadValue<Vector2>();
        isRunning = run != null && run.action.IsPressed();
        if (jump != null && jump.action.WasPressedThisFrame())
        {
            isJumping = true;
        }

        Vector2 mouseInput = look.action.ReadValue<Vector2>();
        cameraYaw += mouseInput.x * mouseSensibility;
        cameraIncline -= mouseInput.y * mouseSensibility;
        cameraIncline = Mathf.Clamp(cameraIncline, -80f, 80f);

        cameraOrientation.localRotation = Quaternion.Euler(0f, cameraYaw, 0f);
        camera.localRotation = Quaternion.Euler(cameraIncline, 0f, 0f);
    }

    private void FixedUpdate()
    {
        Vector3 direction = cameraOrientation.right * movementDirection.x
            + cameraOrientation.forward * movementDirection.y;
        direction = Vector3.ClampMagnitude(direction, 1f);

        float movementSpeed = isRunning ? runSpeed : walkSpeed;
        Vector3 movementDirectionAndSpeed = direction * movementSpeed;
        Vector3 actualSpeed = rb.linearVelocity;
        Vector3 speedChange = new Vector3(movementDirectionAndSpeed.x - actualSpeed.x, 0f, movementDirectionAndSpeed.z - actualSpeed.z);

        rb.AddForce(speedChange, ForceMode.VelocityChange);

        if (isJumping && isGrounded())
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        isJumping = false;
    }

    private bool isGrounded()
    {
        Vector3 groundCheck = rb.position + Vector3.down * 0.9f;
        return Physics.CheckSphere(groundCheck, 0.25f, groundLayer, QueryTriggerInteraction.Ignore);
    }
}