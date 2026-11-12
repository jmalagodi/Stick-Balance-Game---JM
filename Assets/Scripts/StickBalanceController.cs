
using UnityEngine;

public class StickBalanceController : MonoBehaviour
{
    [Header("Balancing")]
    public float controlStrength = 3f;
    public float damping = 0.5f;

    [Header("Debug Controls")]
    public bool enableKeyboardInput = true;
    public float keyboardSensitivity = 1f;

    private Rigidbody rb;

    private Vector2 headInput;
    private Vector2 keyboardInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Keyboard input for debugging
        if (enableKeyboardInput)
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            keyboardInput = new Vector2(
                horizontal,
                vertical
            ) * keyboardSensitivity;
        }
        else
        {
            keyboardInput = Vector2.zero;
        }
    }

    // Receives input from ARKit or another controller
    public void SetHeadTilt(Vector2 tilt)
    {
        headInput = Vector2.ClampMagnitude(tilt, 1f);
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        // Combine keyboard and head tracking input
        Vector2 combinedInput = Vector2.ClampMagnitude(
            headInput + keyboardInput,
            1f
        );

        Vector3 torque = new Vector3(0f, 0f, -combinedInput.x);

        rb.AddTorque(
            torque * controlStrength,
            ForceMode.Acceleration
        );

        // Rotational damping
        rb.AddTorque(
            -rb.angularVelocity * damping,
            ForceMode.Acceleration
        );
    }
}
