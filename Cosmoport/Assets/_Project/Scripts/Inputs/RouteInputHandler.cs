using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class RouteInputHandler : MonoBehaviour, IRouteInput
{
    private PlayerInput _inputActions;
    private InputAction _pointerPress;
    private InputAction _pointerPosition;

    private GameplayInputBlocker _inputBlocker;

    public event Action<Vector2> PointerPressed;
    public event Action<Vector2> PointerMoved;
    public event Action PointerReleased;

    private void Awake()
    {
        _inputActions = new PlayerInput();

        _pointerPress = _inputActions.Player.PointerPress;
        _pointerPosition = _inputActions.Player.PointerPosition;
    }

    private void OnEnable()
    {
        _pointerPress.performed += OnPointerPressed;
        _pointerPress.canceled += OnPointerReleased;
        _pointerPosition.performed += OnPointerMoved;

        _inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        _pointerPress.performed -= OnPointerPressed;
        _pointerPress.canceled -= OnPointerReleased;
        _pointerPosition.performed -= OnPointerMoved;

        _inputActions.Player.Disable();
    }

    private void OnDestroy()
    {
        _inputActions.Dispose();
    }

    private void OnPointerPressed(InputAction.CallbackContext context)
    {
        if(IsInputBlocked())
            return;

        Vector2 position = _pointerPosition.ReadValue<Vector2>();
        PointerPressed?.Invoke(position);
    }

    private void OnPointerMoved(InputAction.CallbackContext context)
    {
        if (IsInputBlocked())
            return;

        Vector2 position = context.ReadValue<Vector2>();
        PointerMoved?.Invoke(position);
    }

    private void OnPointerReleased(InputAction.CallbackContext context)
    {
        if (IsInputBlocked())
            return;

        PointerReleased?.Invoke();
    }

    private bool IsInputBlocked()
    {
        return _inputBlocker.IsBlocked;
    }

    [Inject]
    private void Construct(GameplayInputBlocker inputBlocker)
    {
        _inputBlocker = inputBlocker; 
    }
}