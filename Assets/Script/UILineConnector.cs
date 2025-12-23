using UnityEngine;

public class UILineConnector : MonoBehaviour
{
    [Header("Points")]
    public RectTransform startPoint;
    public RectTransform endPoint;

    [Header("Line Style")]
    public float thickness = 5f;

    RectTransform line;
    RectTransform parentRT;

    void Awake()
    {
        line = GetComponent<RectTransform>();
        parentRT = line.parent as RectTransform;

        // Line grows from left center
        line.pivot = new Vector2(0, 0.5f);
        line.localScale = Vector3.one;
    }

    void Start()
    {
        DrawLine();
    }

    public void DrawLine()
    {
        if (startPoint == null || endPoint == null) return;

        // Convert world → parent local space
        Vector3 startLocal = parentRT.InverseTransformPoint(startPoint.position);
        Vector3 endLocal   = parentRT.InverseTransformPoint(endPoint.position);

        Vector3 dir = endLocal - startLocal;
        float distance = dir.magnitude;

        // Position
        line.localPosition = startLocal;

        // Rotation
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        line.localRotation = Quaternion.Euler(0, 0, angle);

        // Size
        line.sizeDelta = new Vector2(distance, thickness);
    }
}
