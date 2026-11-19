
using UnityEngine;
using UnityEngine.UI;

public class StickAngleGauge : MonoBehaviour
{
    [Header("References")]
    public Transform stick;
    public Image fillArc;
    public Text angleText;

    [Header("Gauge Settings")]
    public float maxAngle = 90f;

    [Header("Colors")]
    public Color safeColor = Color.green;
    public Color warningColor = Color.yellow;
    public Color dangerColor = Color.red;

    void Update()
    {
        if (stick == null || fillArc == null)
            return;

        // Calculate how far the stick is tilted from upright
        float angle = Vector3.Angle(stick.up, Vector3.up);

        // Convert angle to a value between 0 and 1
        float normalizedAngle = Mathf.Clamp01(angle / maxAngle);

        // Update the gauge fill
        fillArc.fillAmount = normalizedAngle;

        // Gradually change color from green to yellow to red
        if (normalizedAngle < 0.5f)
        {
            fillArc.color = Color.Lerp(
                safeColor,
                warningColor,
                normalizedAngle * 2f
            );
        }
        else
        {
            fillArc.color = Color.Lerp(
                warningColor,
                dangerColor,
                (normalizedAngle - 0.5f) * 2f
            );
        }

        // Update the displayed angle
        if (angleText != null)
        {
            angleText.text = angle.ToString("F0") + "°";
        }
    }
}
