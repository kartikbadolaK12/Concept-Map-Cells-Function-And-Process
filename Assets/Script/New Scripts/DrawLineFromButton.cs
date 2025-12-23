using UnityEngine;

public class DrawLineFromButton : MonoBehaviour
{
    public RectTransform uiButtonTransform;
    public Transform cellPoint;
    public LineRenderer lineRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
 void Update()
{
    if (cellPoint != null && uiButtonTransform != null)
    {
        Vector3 startPos = uiButtonTransform.position;
        Vector3 worldStart = Camera.main.ScreenToWorldPoint(new Vector3(startPos.x, startPos.y, 10f)); // 10 = distance from camera
        Vector3 endPos = cellPoint.position;

        lineRenderer.SetPosition(0, worldStart);
        lineRenderer.SetPosition(1, endPos);
    }
}

}
