using UnityEngine;

public class RotateClip : MonoBehaviour
{
    [Tooltip("The target Y rotation (in degrees).")]
    public float targetYRotation = -57.55f;

    [Tooltip("How fast to rotate (degrees per second). Set 0 for instant.")]
    public float rotationSpeed = 120f;

    private bool shouldRotate = false;
    private Quaternion targetRotation;
    public GameObject clipOutline;
    public GameObject scopeOutline;
    public GameObject scopeCollider;
    public TypewriterEffect typewriter;
    public AudioManager audioManager;
    public AudioClip clipSound;
public string message = "Adjust the lens to focus... Perfect!";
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
                    scopeOutline.SetActive(true);
                    scopeCollider.GetComponent<Collider>().enabled = true;
                }
            }
        }
    }

    void OnMouseDown()
    {
  
        // When the user clicks this object, begin rotating
        gameObject.GetComponent<Collider>().enabled = false;
        shouldRotate = true;
        clipOutline.SetActive(false);
        audioManager.StopAudio();
          audioManager.PlayAudio(clipSound);
        typewriter.StartTypewriter(message);
      
    }
}
