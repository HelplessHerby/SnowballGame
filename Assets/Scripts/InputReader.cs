using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference crouchAction;
    [SerializeField] private InputActionReference attackAction;

    public Vector2 Move => moveAction.action.ReadValue<Vector2>();
    public Vector2 Look => lookAction.action.ReadValue<Vector2>();
    public bool CrouchHeld => crouchAction.action.IsPressed();
    public bool AttackHeld => attackAction.action.IsPressed();

    public event Action JumpPressed;
    public event Action AttackPressed;
    public event Action AttackReleased;

    private void OnEnable()
    {
        moveAction.action.Enable();
        lookAction.action.Enable();
        jumpAction.action.Enable();
        crouchAction.action.Enable();
        attackAction.action.Enable();

        jumpAction.action.performed += OnJumpPerformed;
        attackAction.action.performed += OnAttackPerformed;
        attackAction.action.canceled += OnAttackCanceled;
    }

    private void OnDisable()
    {
        jumpAction.action.performed -= OnJumpPerformed;
        attackAction.action.performed -= OnAttackPerformed;
        attackAction.action.canceled -= OnAttackCanceled;

        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();
        crouchAction.action.Disable();
        attackAction.action.Disable();
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx) 
        => JumpPressed?.Invoke();
    private void OnAttackPerformed(InputAction.CallbackContext ctx) 
        => AttackPressed?.Invoke();
    private void OnAttackCanceled(InputAction.CallbackContext ctx) 
        => AttackReleased?.Invoke();
}