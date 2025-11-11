using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class VRBallController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    public float acceleration = 10f;
    public float maxSpeed = 8f;

    [Header("Input Actions")]
    public InputActionProperty moveAction;   // Right joystick
    public InputActionProperty resetAction;  // Left trigger

    private Rigidbody rb;
    private Camera mainCamera;
    private Vector3 initialPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;
        initialPosition = transform.position;

        if (resetAction.action != null)
            resetAction.action.performed += OnResetPressed;
    }

    void OnDestroy()
    {
        if (resetAction.action != null)
            resetAction.action.performed -= OnResetPressed;
    }

    void FixedUpdate()
    {
        if (moveAction.action == null)
            return;

        rb.useGravity = true;

        // Read joystick or touchpad input
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        if (input.sqrMagnitude < 0.01f)
            return;

        // Move relative to headset direction
        Vector3 forward = mainCamera.transform.forward;
        Vector3 right = mainCamera.transform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDir = (forward * input.y + right * input.x).normalized;
        Vector3 force = moveDir * acceleration;

        rb.AddForce(force * speed * Time.fixedDeltaTime, ForceMode.Impulse);

        // Clamp velocity
        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }

    private void OnResetPressed(InputAction.CallbackContext ctx)
    {
        transform.position = initialPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        Debug.Log("Ball reset");
    }
}
