
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class StickNoseAttachment : MonoBehaviour
{
    public ARFaceManager faceManager;
    public string noseAnchorName = "NoseAnchor";

    private ConfigurableJoint stickJoint;
    private ARFace connectedFace;

    void Start()
    {
        stickJoint = GetComponent<ConfigurableJoint>();

        if (stickJoint == null)
            Debug.LogError("Stick needs a Configurable Joint!");
    }

    void Update()
    {
        if (stickJoint == null || faceManager == null)
            return;

        // Find a tracked face
        ARFace face = null;

        foreach (ARFace currentFace in faceManager.trackables)
        {
            if (currentFace.trackingState ==
                UnityEngine.XR.ARSubsystems.TrackingState.Tracking)
            {
                face = currentFace;
                break;
            }
        }

        if (face == null)
        {
            connectedFace = null;
            stickJoint.connectedBody = null;
            return;
        }

        // Only reconnect when the tracked face changes
        if (face == connectedFace)
            return;

        Transform nose = FindChild(face.transform, noseAnchorName);

        if (nose == null)
        {
            Debug.LogError("Could not find NoseAnchor on tracked face!");
            return;
        }

        Rigidbody noseBody = nose.GetComponent<Rigidbody>();

        if (noseBody == null)
        {
            Debug.LogError("NoseAnchor needs a Rigidbody!");
            return;
        }

        // Connect stick to the runtime NoseAnchor
        stickJoint.connectedBody = noseBody;
        stickJoint.connectedAnchor = Vector3.zero;

        connectedFace = face;

        Debug.Log("Stick connected to tracked NoseAnchor!");
    }

    Transform FindChild(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
                return child;

            Transform result = FindChild(child, childName);

            if (result != null)
                return result;
        }

        return null;
    }
}
