
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ArCoreHeadController : MonoBehaviour
{
    [Header("AR References")]
    public ARFaceManager faceManager;
    public Camera arCamera;
    public StickBalanceController balanceController;

    [Header("Head Tilt Settings")]
    public float maxTiltAngle = 20f;
    public bool invertDirection = false;

    private ARFace trackedFace;
    private Vector3 neutralUp;
    private bool calibrated = false;

    void OnEnable()
    {
        if (faceManager != null)
            faceManager.facesChanged += OnFacesChanged;
    }

    void OnDisable()
    {
        if (faceManager != null)
            faceManager.facesChanged -= OnFacesChanged;

        if (balanceController != null)
            balanceController.SetHeadTilt(Vector2.zero);
    }

    void OnFacesChanged(ARFacesChangedEventArgs args)
    {
        if (args.added.Count > 0)
        {
            trackedFace = args.added[0];
            calibrated = false;
        }

        foreach (ARFace face in args.removed)
        {
            if (face == trackedFace)
            {
                trackedFace = null;
                calibrated = false;

                if (balanceController != null)
                    balanceController.SetHeadTilt(Vector2.zero);
            }
        }
    }

    void Update()
    {
        if (trackedFace == null || arCamera == null ||
            balanceController == null)
            return;

        if (trackedFace.trackingState != TrackingState.Tracking)
        {
            balanceController.SetHeadTilt(Vector2.zero);
            calibrated = false;
            return;
        }

        // Get the face's upward direction relative to the camera
        Vector3 cameraForward = arCamera.transform.forward;

        Vector3 faceUp = Vector3.ProjectOnPlane(
            trackedFace.transform.up,
            cameraForward
        ).normalized;

        // Establish neutral head position
        if (!calibrated)
        {
            neutralUp = faceUp;
            calibrated = true;
            return;
        }

        // Calculate left/right head tilt
        float tiltAngle = Vector3.SignedAngle(
            neutralUp,
            faceUp,
            cameraForward
        );

        // Convert angle into a value between -1 and 1
        float tiltInput = Mathf.Clamp(
            tiltAngle / Mathf.Max(maxTiltAngle, 1f),
            -1f,
            1f
        );

        if (invertDirection)
            tiltInput *= -1f;

        // Send input to the balancing controller
        balanceController.SetHeadTilt(
            new Vector2(tiltInput, 0f)
        );
    }
}
