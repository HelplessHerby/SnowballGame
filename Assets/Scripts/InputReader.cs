using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    public bool GameplayEnabled { get; private set; } = true;
    
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference crouchAction;
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference pauseAction;

    public Vector2 Move => GameplayEnabled ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
    public Vector2 Look => GameplayEnabled ? lookAction.action.ReadValue<Vector2>() : Vector2.zero;
    public bool CrouchHeld => GameplayEnabled && crouchAction.action.IsPressed();
    public bool AttackHeld => GameplayEnabled && attackAction.action.IsPressed();

    public event Action JumpPressed;
    public event Action AttackPressed;
    public event Action AttackReleased;
    public event Action PausePressed;

    public void SetGameplayEnabled(bool enabled)
    {
        if (GameplayEnabled == enabled) return;
        GameplayEnabled = enabled;

        if (!enabled && attackAction.action.IsPressed())
            AttackReleased?.Invoke(); //force player out of attacking if paused mid-hold
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        lookAction.action.Enable();
        jumpAction.action.Enable();
        crouchAction.action.Enable();
        attackAction.action.Enable();
        pauseAction.action.Enable();

        jumpAction.action.performed += OnJumpPerformed;
        attackAction.action.performed += OnAttackPerformed;
        attackAction.action.canceled += OnAttackCanceled;
        pauseAction.action.performed += OnPauseStarted;
    }

    private void OnDisable()
    {
        jumpAction.action.performed -= OnJumpPerformed;
        attackAction.action.performed -= OnAttackPerformed;
        attackAction.action.canceled -= OnAttackCanceled;
        pauseAction.action.performed -= OnPauseStarted;

        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();
        crouchAction.action.Disable();
        attackAction.action.Disable();
        pauseAction.action.Disable();
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx) 
    {
        if(GameplayEnabled)
            JumpPressed?.Invoke();
    }
    
    private void OnAttackPerformed(InputAction.CallbackContext ctx) 
    {
        if(GameplayEnabled)
            AttackPressed?.Invoke();
    }
    
    private void OnAttackCanceled(InputAction.CallbackContext ctx) 
    {
        if(GameplayEnabled)
            AttackReleased?.Invoke();
    }
    
    private void OnPauseStarted(InputAction.CallbackContext ctx)
        => PausePressed?.Invoke();
}