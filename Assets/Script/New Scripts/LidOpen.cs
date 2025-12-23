using UnityEngine;

public class LidOpen : MonoBehaviour
{
    [Header("Lid Rotation Settings")]
    public float closedZ = 173.8f;     // Starting rotation (closed)
    public float openZ = -4.55f;       // Target rotation (open)
    public float speed = 50f;          // Degrees per second
    public GameObject glassSlideCase;
    public GameObject miscroscopeSlideFixedOutlineDummy;
    public GameObject lidOpenOutline;
    private bool isOpening = false;
    public UIPanelPivotLerp uIPanelPivotLerp;
    void Start()
    {
        // Start closed
        Vector3 angles = transform.localEulerAngles;
        transform.localEulerAngles = new Vector3(angles.x, angles.y, closedZ);
    }

    void Update()
    {
        if (isOpening)
        {
         
            lidOpenOutline.SetActive(false);
            // Smoothly move from closedZ → openZ
            float currentZ = Mathf.MoveTowardsAngle(transform.localEulerAngles.z, openZ, speed * Time.deltaTime);
            transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, currentZ);

            // Stop when fully opened
            if (Mathf.Abs(Mathf.DeltaAngle(currentZ, openZ)) < 0.1f)
            {
                isOpening = false;
                  ShowLabel();
            } 
        }
    }

    // 🖱️ Detect mouse or touch click
    void OnMouseDown()
    {     uIPanelPivotLerp.TogglePanel();
        OpenLid();
      
    }

    // 🔹 Call this to start opening
    public void OpenLid()
    {
        isOpening = true;
    }
    public void ShowLabel()
    {
        // Implement label showing logic here
        glassSlideCase.SetActive(true);
        miscroscopeSlideFixedOutlineDummy.SetActive(true);
    }
}
