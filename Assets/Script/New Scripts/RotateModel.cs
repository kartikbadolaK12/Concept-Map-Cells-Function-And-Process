using UnityEngine;

public class RotateModel : MonoBehaviour
{
    [Header("Rotation speed (degrees per second)")]
    public Vector3 rotationSpeed = new Vector3(0f, 50f, 0f); // X, Y, Z

    [Header("Space")]
    public bool useWorldSpace = false; // false = local/self, true = world

    void Update()
    {
        // Rotate each frame
        if (useWorldSpace)
            transform.Rotate(rotationSpeed * Time.deltaTime, Space.World);
        else
            transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);
    }
}
