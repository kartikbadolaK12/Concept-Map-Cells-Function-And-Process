using UnityEngine;

[DisallowMultipleComponent]
public class LookAtCamera : MonoBehaviour
{
    [Tooltip("Leave empty to use Camera.main. Assign if you want a specific camera.")]
    public Camera targetCamera;

    [Header("Behavior")]
    [Tooltip("Keep only the Y axis rotation (billboard stays upright).")]
    public bool onlyRotateY = true;

    [Tooltip("Extra yaw to apply after looking at camera. Use 180 if your model faces -Z.")]
    public float yawOffsetDegrees = 180f;   // <-- set 0 if your model faces +Z correctly

    [Tooltip("Optional: smooth rotation speed (deg/sec). Set 0 for instant.")]
    public float smoothDegreesPerSecond = 0f;

    void Awake()
    {
        if (!targetCamera) targetCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (!targetCamera) return;

        // Direction from this object to camera
        Vector3 toCam = targetCamera.transform.position - transform.position;

        if (onlyRotateY)
        {
            // Flatten to horizontal plane to avoid tilting
            toCam.y = 0f;
            if (toCam.sqrMagnitude < 0.0001f) return;

            Quaternion look = Quaternion.LookRotation(toCam, Vector3.up);
            // Apply yaw offset to handle models authored to face -Z
            look *= Quaternion.Euler(0f, yawOffsetDegrees, 0f);

            if (smoothDegreesPerSecond > 0f)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, look, smoothDegreesPerSecond * Time.deltaTime);
            }
            else
            {
                transform.rotation = look;
            }
        }
        else
        {
            if (toCam.sqrMagnitude < 0.0001f) return;

            // Full look (uses world up to avoid banking)
            Quaternion look = Quaternion.LookRotation(toCam, Vector3.up);
            look *= Quaternion.Euler(0f, yawOffsetDegrees, 0f);

            if (smoothDegreesPerSecond > 0f)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, look, smoothDegreesPerSecond * Time.deltaTime);
            }
            else
            {
                transform.rotation = look;
            }
        }
    }
}
