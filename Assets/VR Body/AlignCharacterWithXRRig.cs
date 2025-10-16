using UnityEngine;

public class AlignCharacterWithXRRig : MonoBehaviour
{
    public Transform xrRig; // Reference to the XR Origin or XR Rig
    public Transform characterModel; // Reference to the character model

    void LateUpdate()
    {
        if (xrRig == null || characterModel == null)
        {
            Debug.LogWarning("XR Rig or Character Model is not assigned.");
            return;
        }

        // Align the character's position with the XR Rig's position
        Vector3 characterPosition = characterModel.position;
        characterPosition.x = xrRig.position.x;
        characterPosition.z = xrRig.position.z;
        characterModel.position = characterPosition;

        // Align the character's rotation with the XR Rig's rotation (Y-axis only)
        Vector3 characterRotation = characterModel.eulerAngles;
        characterRotation.y = xrRig.eulerAngles.y;
        characterModel.eulerAngles = characterRotation;
    }
}
