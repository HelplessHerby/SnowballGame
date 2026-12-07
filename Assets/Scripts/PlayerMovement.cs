
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputReader input;

    [Header("Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;

    [Header("Jumping")]
    [SerializeField] private float jumpHeight;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float groundCheckDistance;

    [Header("Crouching")]
    [SerializeField] private float crouchHeight;
    [SerializeField] private float crouchTransitionSpeed;

    private Rigidbody _rb;
    [SerializeField] private CapsuleCollider _collider;

    private Vector3 _horizontalVelocity;
    private float _standingHeight;
    private Vector3 _standingCenter;
    private bool _isGrounded;
    private bool _jumpQueued;

    public bool IsGrounded => _isGrounded;
    public bool IsCrouching => input.CrouchHeld;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<CapsuleCollider>();

        _standingHeight = _collider.height;
        _standingCenter = _collider.center;
    }

    private void OnEnable()
        => input.JumpPressed += OnJumpPressed;

    private void OnDisable()
        => input.JumpPressed -= OnJumpPressed;
    
    private void Update()
        => UpdateCrouch();

    private void FixedUpdate()
    {
        UpdateGrounded();
        UpdateMovement();
        UpdateJump();
    }

    private void OnJumpPressed()
    {
        _jumpQueued = true;
    }

    private void UpdateMovement()
    {
        var move = input.Move;
        var wishDirection = transform.right * move.x + transform.forward * move.y;
        wishDirection = Vector3.ClampMagnitude(wishDirection, 1f);

        var targetVelocity = wishDirection * moveSpeed;
        var rate = wishDirection.sqrMagnitude > 0.01f ? acceleration : deceleration;

        _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, targetVelocity, rate * Time.fixedDeltaTime);
        _rb.linearVelocity = new Vector3(_horizontalVelocity.x, _rb.linearVelocity.y, _horizontalVelocity.z);
    }

    private void UpdateJump()
    {
        Debug.Log($"Grounded: {IsGrounded}");
        
        if (_jumpQueued && _isGrounded)
        {
            var jumpVelocity = Mathf.Sqrt(2f * Mathf.Abs(Physics.gravity.y) * jumpHeight);
            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, jumpVelocity, _rb.linearVelocity.z);
        }

        _jumpQueued = false;
    }

    private void UpdateGrounded()
    {
        var bounds = _collider.bounds;
        var origin = bounds.center;

        _isGrounded = Physics.Raycast(origin, Vector3.down, bounds.extents.y + groundCheckDistance, groundMask);
    }

    //TODO:
    //fix crouching. just doesnt work and im too retarded to do anything about it yet.
    //collider changes to small ball, but doesnt change player model size (maybe not even an issue since model will be changing later).
    private void UpdateCrouch()
    {
        Debug.Log($"Grounded: {IsCrouching}");
        
        var targetHeight = input.CrouchHeld ? crouchHeight : _standingHeight;
        var heightDifference = _standingHeight - targetHeight;

        _collider.height = Mathf.Lerp(_collider.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
        _collider.center = _standingCenter - Vector3.up * (heightDifference * 0.5f);
    }
}