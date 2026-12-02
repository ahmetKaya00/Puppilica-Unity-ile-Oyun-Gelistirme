using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float forwardSpeed = 12f;
    [SerializeField] private float maxSpeed = 30f;
    [SerializeField] private float speedIncreaseRate = 0.4f;
    [SerializeField] private float laneDistance = 3f;
    [SerializeField] private float laneChangeSpeed = 15f;
    [SerializeField] private float jumpForce = 6f;

    [Header("Swipe (Kaydırma) Hassasiyeti")]
    [SerializeField] private float minSwipeDistance = 50f;

    private Rigidbody rb;
    private RunnerInput inputActions;

    private int currentLane = 1;
    private bool isGrounded = true;
    private Vector2 startTouchPos;
    private bool isSwiping = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputActions = new RunnerInput();
    }
    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.TouchPress.started += OnTouchStarted;
        inputActions.Player.TouchPress.canceled += OnTouchEnded;
    }
    private void OnDisable()
    {
        inputActions.Player.TouchPress.started -= OnTouchStarted;
        inputActions.Player.TouchPress.canceled -= OnTouchEnded;
        inputActions.Disable();
    }
    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        if(forwardSpeed < maxSpeed)
        {
            forwardSpeed += speedIncreaseRate * Time.deltaTime;
        }
    }

    private void OnTouchStarted(InputAction.CallbackContext context)
    {
        startTouchPos = inputActions.Player.TouchPosition.ReadValue<Vector2>();
        isSwiping = true;
    }
    private void OnTouchEnded(InputAction.CallbackContext context)
    {
        if (!isSwiping) return;

        Vector2 endTouchPos = inputActions.Player.TouchPosition.ReadValue<Vector2>();
        Vector2 swipeDelta = endTouchPos - startTouchPos;

        if(swipeDelta.magnitude >= minSwipeDistance)
        {
            if(Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
            {
                if(swipeDelta.x > 0)
                {
                    ChangeLane(1);
                }
                else
                {
                    ChangeLane(-1);
                }
            }
            else
            {
                if (swipeDelta.y > 0)
                    Jump();
            }
        }
        isSwiping = false;
    }
    private void ChangeLane(int direction)
    {
        currentLane = Mathf.Clamp(currentLane + direction, + 0, 2);
    }

    private void Jump()
    {
        if (!isGrounded) return;

        isGrounded = false;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void FixedUpdate()
    {
        float targetX = (currentLane - 1) * laneDistance;
        float newX = Mathf.Lerp(rb.position.x, targetX, laneChangeSpeed * Time.fixedDeltaTime);
        Vector3 targetPosition = new Vector3(newX, rb.position.y, rb.position.z + forwardSpeed * Time.fixedDeltaTime);
        rb.MovePosition(targetPosition);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameManager.Instance.TriggerGameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Coin"))
        {
            GameManager.Instance.AddCoin(1);
            Destroy(other.gameObject);
        }
    }
}
