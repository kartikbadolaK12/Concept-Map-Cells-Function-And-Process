using UnityEngine;

public class HandlerClip : MonoBehaviour
{
    [Tooltip("The target Y rotation (in degrees).")]
    public float targetYRotation = -57.55f;

    [Tooltip("How fast to rotate (degrees per second). Set 0 for instant.")]
    public float rotationSpeed = 120f;

    private bool shouldRotate = false;
    private Quaternion targetRotation;

    void Start()
    {
        // Build the target rotation based on the current X/Z and desired Y
        targetRotation = Quaternion.Euler(transform.eulerAngles.x, targetYRotation, transform.eulerAngles.z);
    }

    void Update()
    {
        if (shouldRotate)
        {
            if (rotationSpeed <= 0f)
            {
                // Instant rotation
                transform.rotation = targetRotation;
                shouldRotate = false;
            }
            else
            {
                // Smooth rotation
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );

                // Stop when close enough
                if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
                {
                    transform.rotation = targetRotation;
                    shouldRotate = false;
                }
            }
        }
    }

    void OnMouseDown()
    {
        // When the user clicks this object, begin rotating
        shouldRotate = true;
    }
}
