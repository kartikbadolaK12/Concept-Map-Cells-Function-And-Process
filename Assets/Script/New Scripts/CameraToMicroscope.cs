using UnityEngine;

public class CameraToMicroscope : MonoBehaviour
{
    [Header("References")]
    public Transform orbitParent;          // The parent that holds the camera (orbit control)
    public Transform microscopeViewPoint;  // Empty GameObject placed at the microscope eyepiece

    [Header("Settings")]
    public float moveSpeed = 2f;
    public float rotateSpeed = 2f;

    private bool moveToMicroscope = false;

    void Update()
    {
        if (moveToMicroscope && orbitParent != null && microscopeViewPoint != null)
        {
            orbitParent.position = Vector3.Lerp(
                orbitParent.position,
                microscopeViewPoint.position,
                Time.deltaTime * moveSpeed
            );

            orbitParent.rotation = Quaternion.Slerp(
                orbitParent.rotation,
                microscopeViewPoint.rotation,
                Time.deltaTime * rotateSpeed
            );
        }
    }

    void OnMouseDown()
    {
        moveToMicroscope = true;
    }
}
