using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private GameControls _gameControls;

    private Vector2 _moveInput;

    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 7f;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _gameControls = new GameControls();
    }

    private void OnEnable()
    {
        _gameControls.Player.Enable();

        _gameControls.Player.Jump.performed += OnJumpPerformed;

        _gameControls.Player.Move.performed += OnMoveChanced;
        _gameControls.Player.Move.canceled += OnMoveChanced;

    }

    private void OnDisable()
    {
        _gameControls.Player.Jump.performed -= OnJumpPerformed;

        _gameControls.Player.Move.performed -= OnMoveChanced;
        _gameControls.Player.Move.canceled -= OnMoveChanced;
        _gameControls.Player.Disable();
    }

    private void OnMoveChanced(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void OnJumpPerformed(InputAction.CallbackContext context) {
        _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void FixedUpdate()
    {
        Vector3 targetVelocity = new Vector3(_moveInput.x * moveSpeed, _rb.linearVelocity.y, _moveInput.y * moveSpeed);

        _rb.linearVelocity = targetVelocity;

    }
}
