using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 moveValue, lookInput;
    [Header("Camera")]
    public GameObject cam;
    public float mouseSens = 0.15f;
    public float xRotation;
    [Header("Movement")]
    public bool isSprinting;
    public float moveSpeed, sprintSpeed;
    public Rigidbody rb;
    public float jumpHeight = 5f;
    public LayerMask ground;
    public float groundCheckDist = 1.1f;
    private bool isGrounded;
    [Header("Crouching")]
    public float crouchSpeed = 2.5f;
    public float crouchHeight = 1f;
    public float standHeight = 2f;
    public float crouchTransitionSpeed = 8f;
    public CapsuleCollider playerCollider;

    public bool isCrouching;
    public void moveInput(InputAction.CallbackContext ctx)
    {
        moveValue = ctx.ReadValue<Vector2>();
    }
    public void mouseInput(InputAction.CallbackContext ctx)
    {
        lookInput = ctx.ReadValue<Vector2>();
    }
    public void jumpInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
        }
    }
    public void Sprint(InputAction.CallbackContext ctx)
    {
        isSprinting = ctx.ReadValueAsButton();
    }
    public void crouchInput(InputAction.CallbackContext ctx)
    {
        isCrouching = ctx.ReadValueAsButton();
    }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void Update()
    {
        float targetHeight = isCrouching ? crouchHeight : standHeight;

        playerCollider.height = Mathf.Lerp(
            playerCollider.height,
            targetHeight,
            crouchTransitionSpeed * Time.deltaTime
        );

        playerCollider.center = new Vector3(
            playerCollider.center.x,
            playerCollider.height / 2f,
            playerCollider.center.z
        );
        float targetFOV = isSprinting ? 100 : 85;
        Camera playerCamera = cam.GetComponent<Camera>();
        playerCamera.fieldOfView = Mathf.Lerp(
            playerCamera.fieldOfView,
            targetFOV,
            5 * Time.deltaTime
        );
        Vector3 targetCameraPosition = new Vector3(
                cam.transform.localPosition.x,
                isCrouching ? 0.6f : 1f,
                cam.transform.localPosition.z
        );

        cam.transform.localPosition = Vector3.Lerp(
            cam.transform.localPosition,
            targetCameraPosition,
            crouchTransitionSpeed * Time.deltaTime
        );
        isGrounded = Physics.Raycast(transform.position,Vector3.down, groundCheckDist, ground);
        float mouseX = lookInput.x * mouseSens;
        float mouseY = lookInput.y * mouseSens;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }
    private void FixedUpdate()
    {
        float currentSpeed;

        if (isCrouching)
            currentSpeed = crouchSpeed;
        else if (isSprinting)
            currentSpeed = sprintSpeed;
        else
            currentSpeed = moveSpeed;
        float horizontal = moveValue.x;
        float vertical = moveValue.y;
        Vector3 Movement = this.transform.right * horizontal + this.transform.forward * vertical;
        Movement = Movement.normalized * currentSpeed;

        rb.linearVelocity = new Vector3(Movement.x, rb.linearVelocity.y, Movement.z);
    }
}
