using UnityEngine;

public class CameraPanToMicroscope : MonoBehaviour
{
    [Header("Orbit Camera Reference")]
    // public AdvancedOrbitCamera orbitCamera;  // Assign in Inspector

    [Header("Microscope Camera View Settings")]
    public float microscopeZoom = 3f;
    public float microscopeVerticalRotation = 10f;
    public float microscopeHorizontalRotation = 0f;

    [Header("Microscope Angle Limits")]
    public float microscopeMinVerticalAngle = 0f;
    public float microscopeMaxVerticalAngle = 30f;

    [Header("Transition Settings")]
    public bool smoothTransition = true;
    public float transitionSpeed = 2f;

    private bool moveToMicroscope = false;
    public CameraToMicroscope cameraToMicroscopeScript;
    public Transform overviewTransform;
    // ✅ NEW: overview preset + flag
    [Header("Overview (Return) View Settings")]
    public float overviewZoom = 6f;
    public float overviewVerticalRotation = 15f;
    public float overviewHorizontalRotation = 180f;
    public float overviewMinVerticalAngle = -20f;
    public float overviewMaxVerticalAngle = 60f;
    private bool moveToOverview = false;

    public GameObject micorscopeOverlay;
    public MicroscopeArriveTrigger arriveTrigger;
    public GameObject microscopeOutline;
    public GameObject MiniMicroscope;

    private void OnMouseDown()
    {
        // if (orbitCamera == null) return;
        // orbitCamera.enabled = true;
        moveToMicroscope = true;
        moveToOverview = false;
        microscopeOutline?.SetActive(false);
        MiniMicroscope.SetActive(false);
    }

    private void Update()
    {
        // if (orbitCamera == null) return;

        // if (moveToMicroscope)
        // {
        //     if (smoothTransition)
        //     {
        //         orbitCamera.defaultZoom = Mathf.Lerp(orbitCamera.defaultZoom, microscopeZoom, Time.deltaTime * transitionSpeed);
        //         orbitCamera.defaultVerticalRotation = Mathf.Lerp(orbitCamera.defaultVerticalRotation, microscopeVerticalRotation, Time.deltaTime * transitionSpeed);
        //         orbitCamera.defaultHorizontalRotation = Mathf.Lerp(orbitCamera.defaultHorizontalRotation, microscopeHorizontalRotation, Time.deltaTime * transitionSpeed);
        //         orbitCamera.minVerticalAngle = Mathf.Lerp(orbitCamera.minVerticalAngle, microscopeMinVerticalAngle, Time.deltaTime * transitionSpeed);
        //         orbitCamera.maxVerticalAngle = Mathf.Lerp(orbitCamera.maxVerticalAngle, microscopeMaxVerticalAngle, Time.deltaTime * transitionSpeed);
        //     }
        //     else
        //     {
        //         orbitCamera.defaultZoom = microscopeZoom;
        //         orbitCamera.defaultVerticalRotation = microscopeVerticalRotation;
        //         orbitCamera.defaultHorizontalRotation = microscopeHorizontalRotation;
        //         orbitCamera.minVerticalAngle = microscopeMinVerticalAngle;
        //         orbitCamera.maxVerticalAngle = microscopeMaxVerticalAngle;
        //     }

        //     orbitCamera.ApplyInitialView();

        //     if (Mathf.Abs(orbitCamera.defaultZoom - microscopeZoom) < 0.01f &&
        //         Mathf.Abs(orbitCamera.defaultVerticalRotation - microscopeVerticalRotation) < 0.01f &&
        //         Mathf.Abs(orbitCamera.defaultHorizontalRotation - microscopeHorizontalRotation) < 0.01f)
        //     {
        //         orbitCamera.defaultZoom = microscopeZoom;
        //         orbitCamera.defaultVerticalRotation = microscopeVerticalRotation;
        //         orbitCamera.defaultHorizontalRotation = microscopeHorizontalRotation;
        //         orbitCamera.minVerticalAngle = microscopeMinVerticalAngle;
        //         orbitCamera.maxVerticalAngle = microscopeMaxVerticalAngle;
        //         orbitCamera.ApplyInitialView();
        //         moveToMicroscope = false;
        //     }
        // }


        // ✅ NEW: move back to overview
        // ========= move to OVERVIEW =========
        // if (moveToOverview)
        // {
      
     
        //     if (smoothTransition)
        //     {
        //         float s = Time.deltaTime * transitionSpeed;
        //         orbitCamera.defaultZoom = Mathf.Lerp(orbitCamera.defaultZoom, overviewZoom, s);
        //         orbitCamera.defaultVerticalRotation = Mathf.Lerp(orbitCamera.defaultVerticalRotation, overviewVerticalRotation, s);
        //         orbitCamera.defaultHorizontalRotation = Mathf.Lerp(orbitCamera.defaultHorizontalRotation, overviewHorizontalRotation, s);
        //         orbitCamera.minVerticalAngle = Mathf.Lerp(orbitCamera.minVerticalAngle, overviewMinVerticalAngle, s);
        //         orbitCamera.maxVerticalAngle = Mathf.Lerp(orbitCamera.maxVerticalAngle, overviewMaxVerticalAngle, s);
        //     }
        //     else
        //     {
        //         orbitCamera.defaultZoom = overviewZoom;
        //         orbitCamera.defaultVerticalRotation = overviewVerticalRotation;
        //         orbitCamera.defaultHorizontalRotation = overviewHorizontalRotation;
        //         orbitCamera.minVerticalAngle = overviewMinVerticalAngle;
        //         orbitCamera.maxVerticalAngle = overviewMaxVerticalAngle;

           
        //     }

        //     // 3) Apply each frame while converging
        //     orbitCamera.ApplyInitialView();

  
        // }
    }

    // ✅ NEW: minimal public API
    public void GoToOverview()
    {
        moveToMicroscope = false;
        moveToOverview = true;
        if (micorscopeOverlay) micorscopeOverlay.SetActive(false);
    }


}
