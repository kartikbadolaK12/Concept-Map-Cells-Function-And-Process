using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

[DisallowMultipleComponent]
public class MicroscopeArriveTrigger : MonoBehaviour
{
    [Header("What to activate when the camera arrives")]
    public GameObject parentToActivate;   // keep this INACTIVE in the scene
    public GameObject sceneParet;         // main scene parent to hide when activating microscope

    [Header("Which camera triggers this? (leave null to use Camera.main)")]
    public Transform cameraTransform;     // optional; auto-detected if null (Camera.main)
    public string cameraTag = "MainCamera"; // only used as a last fallback

    [Header("Anti-bounce / Dwell")]
    public float dwellTime = 0.10f;

    [Header("Startup Guards")]
    public float startGraceSeconds = 0.50f;
    public bool requireExplicitEnter = true;

    [Header("Filtering")]
    public bool strictCameraMatch = true;
    public LayerMask allowedLayers = ~0;
    public float maxDistanceFromCamera = 3f;

    [Header("Fade effect")]
    public CanvasGroup fadeCanvas;
    public float fadeDuration = 1f;
    public float fadeHoldTime = 0.0f;

    [Header("Video options")]
    public bool autoPlayAllVideos = true;
    public bool usePrepare = true;

    [Header("Debug")]
    public bool verboseDebug = true;
    public float stayLogInterval = 0.25f;

    public GameObject model3D;
    public CameraPanToMicroscope cameraPanScript;
    public GameObject microscope;
    public GameObject microscopeScene;
    public CameraToMicroscope cameraToMicroscopeScript;
    public Transform overviewTransform;

    [Header("Typewriter Effect")]
    public TypewriterEffect typewriter;

    // --- Scene type handling ---
    public enum CellSceneType { AutoDetect, Plant, Animal }
    [Header("Scene Kind (Auto uses scene name)")]
    public CellSceneType sceneKind = CellSceneType.AutoDetect;

    [Header("Plant Messages")]
    [TextArea(2,3)] public string plantMsg1 = "Here’s what plant cells look like under the microscope. Notice how they appear box-like and arranged in rows.";
    [TextArea(2,3)] public string plantMsg2 = "The thick outer boundary you see is the cell wall, which gives the plant cell its shape. Inside is the cytoplasm, and that darker spot is the nucleus.";
    [TextArea(2,3)] public string plantMsg3 = "Let’s zoom into one cell and see what’s inside in more detail!";

    [Header("Animal Messages")]
    [TextArea(2,3)] public string animalMsg1 = "Here’s what animal cells look like under the microscope. Notice their rounded, flexible shape.";
    [TextArea(2,3)] public string animalMsg2 = "Animal cells look rounder and more irregular than plant cells. You can see the cell membrane and a darker nucleus inside.";
    [TextArea(2, 3)] public string animalMsg3 = "Let’s look deeper to explore the parts of an animal cell in detail!";
   
   [Header("Message Timing (seconds)")]
public float delay1 = 1f;
public float delay2 = 10f;
public float delay3 = 18f;
   
    [Header("Audio Clips for Typewriter")]
    public AudioManager audioManager;
    public AudioClip clip1;
    public AudioClip clip2;
            public AudioClip clip3;
    public GameObject viewIn3dBtn;
    // --- private state ---
    private bool activated = false;
    private float insideTimer = 0f;
    private float lastStayLogTime = -999f;
    private float enableAtTime = 0f;
    private bool enteredThisSession = false;
    private bool contentActivatedOnce = false;

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void Awake()
    {
        enableAtTime = Time.time + startGraceSeconds;
        enteredThisSession = false;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
            if (verboseDebug)
                Debug.Log($"[{name}] Auto-assigned cameraTransform from Camera.main: '{cameraTransform.name}'.");
        }

        if (parentToActivate) parentToActivate.SetActive(false);

        var myCol = GetComponent<Collider>();
        if (myCol == null)
            Debug.LogWarning($"[{name}] No Collider found. Add a Box/Sphere collider and tick 'Is Trigger'.");
        else if (!myCol.isTrigger)
            Debug.LogWarning($"[{name}] Collider is not set as Trigger. Set 'Is Trigger' = true.");

        var rb = GetComponent<Rigidbody>();
        if (rb == null)
            Debug.LogWarning($"[{name}] No Rigidbody on trigger. Consider adding a Kinematic Rigidbody to this object so triggers fire reliably.");

        if (cameraTransform == null)
            Debug.LogWarning($"[{name}] No cameraTransform and no Camera.main. Assign cameraTransform, or ensure a Main Camera exists, or set 'cameraTag' and tag the rig.");
    }

    void OnTriggerEnter(Collider other)
    {
        if (activated) return;
        if (Time.time < enableAtTime) return;
        if (!IsCamera(other)) return;

        var camT = GetCamT();
        if (camT == null) return;
        float dist = Vector3.Distance(other.ClosestPoint(camT.position), camT.position);
        if (dist > maxDistanceFromCamera)
        {
            if (verboseDebug) Debug.Log($"[{name}] ENTER ignored: '{other.name}' is {dist:0.##}m from camera (> {maxDistanceFromCamera}m).");
            return;
        }

        enteredThisSession = true;
        insideTimer = 0f;

        if (verboseDebug)
            Debug.Log($"[{name}] ENTER by '{other.name}'. Dwell armed (dwellTime={dwellTime:0.###}s).");
    }

    void OnTriggerStay(Collider other)
    {
        if (activated) return;
        if (Time.time < enableAtTime) return;
        if (!IsCamera(other)) return;

        var camT = GetCamT();
        if (camT == null) return;

        if (requireExplicitEnter && !enteredThisSession)
        {
            if (verboseDebug) 
            // Debug.Log($"[{name}] STAY ignored (spawned inside & no explicit enter yet).");
            return;
        }

        Vector3 closest = other.ClosestPoint(camT.position);
        float dist = Vector3.Distance(closest, camT.position);
        if (dist > maxDistanceFromCamera)
        {
            if (verboseDebug && Time.time - lastStayLogTime >= stayLogInterval)
            {
                lastStayLogTime = Time.time;
                Debug.Log($"[{name}] STAY ignored: '{other.name}' is {dist:0.##}m from camera (> {maxDistanceFromCamera}m).");
            }
            return;
        }

        insideTimer += Time.deltaTime;

        if (verboseDebug && Time.time - lastStayLogTime >= stayLogInterval)
        {
            lastStayLogTime = Time.time;
            Debug.Log($"[{name}] STAY by '{other.name}'. insideTimer={insideTimer:0.###}/{dwellTime:0.###}s (dist={dist:0.##}m)");
        }

        if (insideTimer >= dwellTime)
        {
            activated = true;
            if (verboseDebug)
                Debug.Log($"[{name}] Dwell complete. Starting fade sequence.");
            StartCoroutine(Sequence_DisableThenFadeThenVideos());
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (activated) return;
        if (!IsCamera(other)) return;

        enteredThisSession = false;
        insideTimer = 0f;

        if (verboseDebug)
            Debug.Log($"[{name}] EXIT by '{other.name}'. Dwell reset & disarmed.");
    }

    IEnumerator Sequence_DisableThenFadeThenVideos()
    {
        // 1) Wait 1 second
        yield return new WaitForSeconds(1f);

        // 2) Fade to black
        if (fadeCanvas != null)
            yield return StartCoroutine(FadeCanvas(0f, 1f, fadeDuration));

        // 3) Optional hold
        if (fadeHoldTime > 0f)
            yield return new WaitForSeconds(fadeHoldTime);

        // 4) Fade back in (Activate content during fade back)
        if (fadeCanvas != null)
            yield return StartCoroutine(FadeCanvas(1f, 0f, fadeDuration));
    }

    IEnumerator FadeCanvas(float from, float to, float duration)
    {
        if (fadeCanvas == null) yield break;

        float t = 0f;
        fadeCanvas.gameObject.SetActive(true);
        fadeCanvas.alpha = from;

        while (t < duration)
        {
            t += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }

        fadeCanvas.alpha = to;

        // When we finish fading to black → prep content;
        // when we finish fading to clear → show is already prepared.
        if (Mathf.Approximately(to, 1f))
        {
            // dark now — swap scene content here if needed
            if (sceneParet) sceneParet.SetActive(false);
            ActivateParent(); // sets up text based on scene type
        }
        else
        {
            // back to visible
            fadeCanvas.gameObject.SetActive(false);
        }
    }

    // -------- Core matching ----------
    bool IsCamera(Collider other)
    {
        if (((1 << other.gameObject.layer) & allowedLayers) == 0)
        {
            if (verboseDebug)
                Debug.Log($"[{name}] Ignored '{GetPath(other.transform)}' (layer '{LayerMask.LayerToName(other.gameObject.layer)}' not allowed).");
            return false;
        }

        Transform otherT = other.attachedRigidbody ? other.attachedRigidbody.transform : other.transform;
        Transform camT = GetCamT();

        if (camT == null)
        {
            if (!string.IsNullOrEmpty(cameraTag))
                return other.CompareTag(cameraTag);

            if (verboseDebug)
                Debug.LogWarning($"[{name}] No cameraTransform and no Camera.main. Assign cameraTransform or tag the rig '{cameraTag}'.");
            return false;
        }

        if (strictCameraMatch)
        {
            bool match = (otherT == camT) || otherT.IsChildOf(camT) || camT.IsChildOf(otherT);
            if (!match && verboseDebug)
                Debug.Log($"[{name}] Ignored '{GetPath(otherT)}' (STRICT vs '{GetPath(camT)}').");
            return match;
        }
        else
        {
            if (otherT == camT || otherT.IsChildOf(camT) || camT.IsChildOf(otherT)) return true;
            if (otherT.root == camT.root) return true;
            var camOnOther = otherT.GetComponentInParent<Camera>();
            if (camOnOther != null && Camera.main != null && camOnOther == Camera.main) return true;
            if (!string.IsNullOrEmpty(cameraTag) && other.CompareTag(cameraTag)) return true;

            if (verboseDebug)
                Debug.Log($"[{name}] Ignored '{GetPath(otherT)}' (RELAXED vs '{GetPath(camT)}').");
            return false;
        }
    }

    Transform GetCamT()
    {
        if (cameraTransform != null) return cameraTransform;
        return Camera.main ? Camera.main.transform : null;
    }

    // -------- Activation & Messaging --------
    void ActivateParent()
    {
        if (contentActivatedOnce) return;
        contentActivatedOnce = true;

        if (!parentToActivate)
        {
            Debug.LogWarning($"[{name}] parentToActivate is NULL. Nothing to enable.");
            return;
        }

        parentToActivate.SetActive(true);

        // Pick message set based on scene kind
        var kind = GetResolvedSceneKind();

       if (typewriter != null)
{
    // Public delay variables to set in Inspector
    // (Define these at the top of your script)
    // public float delay1 = 1f;
    // public float delay2 = 10f;
    // public float delay3 = 18f;

    if (kind == CellSceneType.Plant)
    {
        StartCoroutine(TypeFunction(delay1, plantMsg1, clip1));
        StartCoroutine(TypeFunction(delay2, plantMsg2, clip2));
        StartCoroutine(TypeFunction(delay3, plantMsg3, clip3));
    }
    else if (kind == CellSceneType.Animal)
    {
        StartCoroutine(TypeFunction(delay1, animalMsg1, clip1));
        StartCoroutine(TypeFunction(delay2, animalMsg2, clip2));
        StartCoroutine(TypeFunction(delay3, animalMsg3, clip3));
    }
    else
    {
        // Fallback if unknown
        StartCoroutine(TypeFunction(delay1, "Here’s what cells look like under the microscope.", clip1));
        StartCoroutine(TypeFunction(delay2, "Let’s identify the main structures visible here.", clip2));
        StartCoroutine(TypeFunction(delay3, "Now we’ll zoom closer and explore details!", clip3));
    }
}

    }

    CellSceneType GetResolvedSceneKind()
    {
        if (sceneKind != CellSceneType.AutoDetect) return sceneKind;

        string n = SceneManager.GetActiveScene().name.ToLowerInvariant();
        if (n.Contains("plant")) return CellSceneType.Plant;
        if (n.Contains("animal")) return CellSceneType.Animal;
        return CellSceneType.AutoDetect; // unknown → fallback
    }

    IEnumerator TypeFunction(float delay, string message, AudioClip clip = null)
    {
        yield return new WaitForSeconds(delay);
        if(delay==delay3)
        {
            viewIn3dBtn.SetActive(true);
        }
        if (typewriter) typewriter.StartTypewriter(message);
        audioManager.StopAudio();
        audioManager.PlayAudio(clip);
    }

    void OnPreparedPlayOnce(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnPreparedPlayOnce;
        if (verboseDebug) Debug.Log($"[{name}] Prepared '{vp.gameObject.name}', calling Play().");
        vp.Play();
    }

    void OnDrawGizmosSelected()
    {
        var col = GetComponent<Collider>();
        if (!col) return;

        Gizmos.color = new Color(0f, 1f, 0.6f, 0.25f);

        if (col is BoxCollider b)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(b.center, b.size);
            Gizmos.matrix = Matrix4x4.identity;
        }
        else if (col is SphereCollider s)
        {
            Gizmos.DrawSphere(col.bounds.center,
                s.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z));
        }
    }

    string GetPath(Transform t)
    {
        if (t == null) return "NULL";
        System.Text.StringBuilder sb = new System.Text.StringBuilder(t.name);
        var p = t.parent;
        while (p != null) { sb.Insert(0, p.name + "/"); p = p.parent; }
        return sb.ToString();
    }

    // Public trigger you already use
    public void View3DModel()
    {
        StartCoroutine(Show3DModel());
    }

    IEnumerator Show3DModel()
    {
        // Fade to black
        if (fadeCanvas != null)
            yield return StartCoroutine(FadeCanvasNoSideEffects(fadeCanvas.alpha, 1f, .5f));

        // Do camera changes & swaps while black
        if (cameraPanScript) cameraPanScript.GoToOverview();
        yield return new WaitForSeconds(1f);

        if (model3D) model3D.SetActive(true);
        if (cameraPanScript && cameraPanScript.micorscopeOverlay) cameraPanScript.micorscopeOverlay.SetActive(false);
        if (sceneParet) sceneParet.SetActive(true);
        if (microscope) microscope.SetActive(false);
        sceneParet.SetActive(false);

        // optional small delay
        Invoke(nameof(View3D), 0.1f);

        // Fade back
        if (fadeCanvas != null)
            yield return StartCoroutine(FadeCanvasNoSideEffects(1f, 0f, .5f, true));
    }

    public void View3D()
    {
        if (cameraToMicroscopeScript != null &&
            cameraToMicroscopeScript.orbitParent != null &&
            overviewTransform != null)
        {
            StartCoroutine(LerpOrbitToOverview());
        }
    }

    private IEnumerator LerpOrbitToOverview()
    {
        Transform rig = cameraToMicroscopeScript.orbitParent;
        Transform target = overviewTransform;
        float duration = 2f;
        float elapsed = 0f;

        Vector3 startPos = rig.position;
        Quaternion startRot = rig.rotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            rig.position = Vector3.Lerp(startPos, target.position, t);
            rig.rotation = Quaternion.Slerp(startRot, target.rotation, t);
            yield return null;
        }

        rig.position = target.position;
        rig.rotation = target.rotation;

        if (microscopeScene) microscopeScene.SetActive(false);
        // You can trigger a scene-specific intro here too, if desired.
    }

    IEnumerator FadeCanvasNoSideEffects(float from, float to, float duration, bool disableAfter = false)
    {
        if (fadeCanvas == null) yield break;

        fadeCanvas.gameObject.SetActive(true);
        float t = 0f;
        fadeCanvas.alpha = from;

        while (t < duration)
        {
            t += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }

        fadeCanvas.alpha = to;

        if (disableAfter && to <= 0f)
            fadeCanvas.gameObject.SetActive(false);
    }
    // ✅ Combined function that performs the same "GoToOverview + Lerp" logic
public void MoveCameraToOverview()
{
    // Same behavior as your old code
    if (cameraPanScript)
        cameraPanScript.GoToOverview();

    if (cameraToMicroscopeScript != null &&
        cameraToMicroscopeScript.orbitParent != null &&
        overviewTransform != null)
    {
        StartCoroutine(LerpOrbitToOverview());
    }
}

}
