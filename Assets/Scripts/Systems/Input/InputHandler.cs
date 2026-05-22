using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : IInput
{
    private readonly InputActions _inputActions;

    public InputHandler()
    {
        _inputActions = new InputActions();
        _inputActions.Player.Enable();
        _inputActions.Player.Sprint.performed += OnSprintPerformed;
        _inputActions.Player.Sprint.canceled += OnSprintCanceled;
        _inputActions.Player.Attack.performed += OnAttackPerformed;
        _inputActions.Player.Reload.performed += OnReloadPerformed;
    }

    public Vector3 MovementInput
    {
        get
        {
            Vector2 movement = _inputActions.Player.Move.ReadValue<Vector2>().normalized;
            return new Vector3(movement.x, 0f, movement.y);
        }
    }

    public bool IsJumpTriggered => _inputActions.Player.Jump.triggered;
    
    public Vector2 LookInput => _inputActions.Player.Look.ReadValue<Vector2>();
    
    public event Action<bool> OnSprint;
    public event Action OnAttack;
    public event Action OnReload;

    private void OnSprintPerformed(InputAction.CallbackContext context)
    {
        OnSprint?.Invoke(true);
    }

    private void OnSprintCanceled(InputAction.CallbackContext context)
    {
        OnSprint?.Invoke(false);
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        OnAttack?.Invoke();
    }

    private void OnReloadPerformed(InputAction.CallbackContext obj)
    {
        OnReload?.Invoke();
    }
}