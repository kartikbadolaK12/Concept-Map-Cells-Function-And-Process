using UnityEngine;

public class UniversalDrag3D : MonoBehaviour
{
    private Camera cam;
    private bool isDragging = false;
    private Transform draggedObject;
    private Vector3 offset;
    private float zCoord;

    [Header("Snap Settings")]
    public Transform snapTarget;               // Final exact placement
    public float snapRadius = 0.25f;           // Used only if snapArea is null
    public bool snapOnlyOnce = false;
    private bool hasSnapped = false;

    [Tooltip("Optional: Only allow snapping when the object is inside this collider's bounds.")]
    public Collider snapArea;                  // ← Assign a BoxCollider or any Collider that represents the allowed area
    public float areaEdgeTolerance = 0.01f;    // How close to the area edge is still 'inside'

    [Header("Click/Drag Behavior")]
    [Tooltip("Pixels the pointer must move before we treat it as a drag. Prevents 'clicks' from snapping.")]
    public float dragStartThresholdPixels = 6f;

    [Header("Outlines / Visuals")]
    public GameObject glassSlideTableOutline;
    public GameObject ClipOutline;
    public GameObject clipCollider;
    public TypewriterEffect typewriter;
    public AudioManager audioManager;
    public AudioClip audioClip;
    public string message = "Secure it in place using the stage clips.";
    // Internals
    private Vector2 startScreenPos;
    private bool passedDragThreshold = false;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (hasSnapped && snapOnlyOnce)
            return;

        // 🖱️ Mouse Input
        if (Input.GetMouseButtonDown(0))
            TryStartDrag(Input.mousePosition);
        else if (Input.GetMouseButton(0) && isDragging)
            Drag(Input.mousePosition);
        else if (Input.GetMouseButtonUp(0))
            EndDrag();

        // 📱 Touch Input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
                TryStartDrag(touch.position);
            else if (touch.phase == TouchPhase.Moved && isDragging)
                Drag(touch.position);
            else if (touch.phase == TouchPhase.Ended)
                EndDrag();
        }
    }

    // --- Start Drag ---
    void TryStartDrag(Vector2 screenPos)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (!hit.transform.CompareTag("Draggable"))
                return;

            if (glassSlideTableOutline != null)
                glassSlideTableOutline.SetActive(false);

            draggedObject = hit.transform;
            zCoord = cam.WorldToScreenPoint(draggedObject.position).z;
            offset = draggedObject.position - GetWorldPos(screenPos);
            isDragging = true;

            startScreenPos = screenPos;
            passedDragThreshold = false;
        }
    }

    // --- While Dragging ---
    void Drag(Vector2 screenPos)
    {
        if (draggedObject == null || !draggedObject.CompareTag("Draggable"))
            return;

        // Check if we've moved enough to count as a real drag
        if (!passedDragThreshold && (screenPos - startScreenPos).sqrMagnitude >= (dragStartThresholdPixels * dragStartThresholdPixels))
            passedDragThreshold = true;

        draggedObject.position = GetWorldPos(screenPos) + offset;
    }

    // --- End Drag ---
    void EndDrag()
    {
        bool snappedThisFrame = false;

        if (isDragging && draggedObject != null && draggedObject.CompareTag("Draggable"))
        {
            // Only evaluate snapping if we actually dragged OR the object is currently inside the snap area.
            bool allowSnapEvaluation = passedDragThreshold;

            // If they just clicked without dragging, we only snap if it's already inside the area (prevents click-to-snap from far away).
            if (!passedDragThreshold && snapArea != null)
                allowSnapEvaluation = IsInsideArea(draggedObject.position);

            if (allowSnapEvaluation && snapTarget != null)
            {
                bool insideAreaOk = (snapArea == null) ? true : IsInsideArea(draggedObject.position);
                bool withinRadiusOk = (snapArea == null) ? (Vector3.Distance(draggedObject.position, snapTarget.position) <= snapRadius) : true;

                if (insideAreaOk && withinRadiusOk)
                {
                    draggedObject.position = snapTarget.position;
                    hasSnapped = true;
                    snappedThisFrame = true;

                    if (ClipOutline != null)
                        ClipOutline.SetActive(true);
                    clipCollider.GetComponent<Collider>().enabled = true;
                    audioManager.StopAudio();
                    audioManager.PlayAudio(audioClip);
                    typewriter.StartTypewriter(message);
                }
            }
        }

        // Reset
        isDragging = false;
        draggedObject = null;

        // Only disable if actually snapped (and you want to stop future drags)
        if (snappedThisFrame && snapOnlyOnce)
            this.enabled = false;
    }

    // --- Helper: Is position inside the snapArea? ---
    bool IsInsideArea(Vector3 worldPos)
    {
        if (snapArea == null) return false;

        // Use ClosestPoint to be robust with any collider shape
        Vector3 closest = snapArea.ClosestPoint(worldPos);
        float d = Vector3.Distance(worldPos, closest);

        // If inside a non-trigger collider, ClosestPoint returns the same point; for triggers it works too.
        // We consider 'inside' if the closest point is effectively the same location (within tolerance).
        return d <= Mathf.Max(areaEdgeTolerance, 0.0001f);
    }

    // --- Helper: Convert screen to world ---
    Vector3 GetWorldPos(Vector2 screenPos)
    {
        Vector3 point = new Vector3(screenPos.x, screenPos.y, zCoord);
        return cam.ScreenToWorldPoint(point);
    }
}
