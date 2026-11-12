
using UnityEngine;

public class HeadTiltSimulator : MonoBehaviour
{
    public StickBalanceController balanceController;

    [Header("Simulation")]
    public float sensitivity = 1f;

    private Vector2 simulatedTilt;

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        simulatedTilt = new Vector2(
            horizontal,
            vertical
        ) * sensitivity;

        balanceController.SetHeadTilt(simulatedTilt);
    }
}
