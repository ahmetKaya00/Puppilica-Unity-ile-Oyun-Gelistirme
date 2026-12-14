using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

[RequireComponent(typeof(PlayerInput))]
public class AdvancedInputController : MonoBehaviour
{
    public static event Action<string> OnControlSchemeChanged;

    private PlayerInput _playerInput;

    private InputAction _interactAction;
    private InputAction _dashAction;

    private string _currentControlScheme = string.Empty;
    private bool _isUIMode = false;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();

        _interactAction = _playerInput.actions["Interact"];
        _dashAction = _playerInput.actions["Dash"];
    }

    private void OnEnable()
    {
        _interactAction.Enable();
        _dashAction.Enable();
        _interactAction.started += OnInteractStarted;
        _interactAction.performed += OnInteractPerformed;
        _interactAction.canceled += OnInteractCanceled;


        _dashAction.performed += OnDashPerformed;

        _playerInput.onControlsChanged += HandleControlsChanged;
    }

    private void OnDisable()
    {
        _interactAction.started -= OnInteractStarted;
        _interactAction.performed -= OnInteractPerformed;
        _interactAction.canceled -= OnInteractCanceled;


        _dashAction.performed -= OnDashPerformed;

        _playerInput.onControlsChanged -= HandleControlsChanged;

        _interactAction.Disable();
        _dashAction.Disable();
    }

    private void OnInteractStarted(InputAction.CallbackContext context)
    {
        if (context.interaction is HoldInteraction hold)
        {
            Debug.Log($"Hold Başladı sandığı açmak için {hold.duration} saniye bekle!");
        }
    }

    private void OnInteractPerformed(InputAction.CallbackContext context) {

        Debug.Log("Hold Tamamlandı! Sandık Açıldı.");

    }

    private void OnInteractCanceled(InputAction.CallbackContext context) {
        Debug.Log($"Hold İptal işlem yarım kaldı!");
    }

    private void OnDashPerformed(InputAction.CallbackContext context) {
        Debug.Log("MultiTap algılandı. Çift tıklama ile ileri atılma yapıldı.");
    }

    private void HandleControlsChanged(PlayerInput input)
    {
        if(_currentControlScheme != input.currentControlScheme)
        {
            _currentControlScheme = input.currentControlScheme;
            OnControlSchemeChanged?.Invoke(_currentControlScheme);
            Debug.Log("Cihaz Değişti.");
        }
    }

    public void ToggleActionMap()
    {
        _isUIMode = !_isUIMode;

        if (_isUIMode)
        {
            _playerInput.SwitchCurrentActionMap("UI");
            Debug.Log("Action Map UI Moduna geçildi.");
        }
        else
        {
            _playerInput.SwitchCurrentActionMap("Player");
            Debug.Log("Action Map PLayer Moduna geçildi.");
        }
    }

}
