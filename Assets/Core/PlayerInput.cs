using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public UnityEvent<Vector2> OnMovementInput, OnPointerInput;

    public UnityEvent OnJump;
    public UnityEvent OnDash;
    public UnityEvent OnAttack;

    [SerializeField] private InputActionReference movement, jump, dash, attack, pointerPosition;

    private void OnEnable()
    {
        jump.action.performed += PerformJump;
        dash.action.performed += PerformDash;
        attack.action.performed += PerformAttack;
    }

    private void OnDisable()
    {
        jump.action.performed -= PerformJump;
        dash.action.performed -= PerformDash;
        attack.action.performed -= PerformAttack;
    }

    // Update is called once per frame
    private void Update()
    {
        OnMovementInput?.Invoke(movement.action.ReadValue<Vector2>().normalized);
        OnPointerInput?.Invoke(GetPointerInput());
    }


    private Vector2 GetPointerInput()
    {
        Vector2 mousePos = pointerPosition.action.ReadValue<Vector2>();
        return Camera.main.ScreenToWorldPoint(mousePos);
    }

    private void PerformJump(InputAction.CallbackContext obj)
    {
        OnJump?.Invoke();
    }

    private void PerformDash(InputAction.CallbackContext obj)
    {
        OnDash?.Invoke();
    }

    private void PerformAttack(InputAction.CallbackContext obj)
    {
        OnAttack?.Invoke();
    }


}
