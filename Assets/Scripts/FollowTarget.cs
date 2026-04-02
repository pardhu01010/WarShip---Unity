using UnityEngine;

/// <summary>
/// A simple script to make this GameObject follow the position of a target.
/// Attach this to the "CameraPivot" GameObject.
/// </summary>
public class FollowTarget : MonoBehaviour
{
    [Tooltip("The target to follow (the Ship_Root).")]
    public Transform target;
    
    [Tooltip("The Y-axis offset (e.g., 5) to raise the pivot above the ship's center.")]
    public Vector3 positionOffset = new Vector3(0, 5, 0);

    // We use LateUpdate to ensure the camera moves *after* the ship has moved.
    void LateUpdate()
    {
        if (target == null) 
        {
            Debug.LogWarning("FollowTarget script is missing a target!", this);
            return;
        }

        // Set this pivot's position to the target's position, plus any offset
        transform.position = target.position + positionOffset;
    }
}