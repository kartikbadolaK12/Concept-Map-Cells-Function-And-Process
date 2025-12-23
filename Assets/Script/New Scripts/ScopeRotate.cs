using UnityEngine;
using UnityEngine.SceneManagement;

public class ScopeRotate : MonoBehaviour
{
    [Header("Rotation Settings")]
    public GameObject ScopeOutline;
    public GameObject MicroscopeOutline;

    public float rotationSpeed = 100f;   // Degrees per second
    public bool allowMultipleClicks = false;

    private bool isRotating = false;
    private float currentRotation = 0f;

    [Header("Refs")]
    public BoxCollider microscopeCollider;
    public CanvasImageBlur canvasImageBlur;
    public TypewriterEffect typewriter;
    public AudioManager audioManager;
    public AudioClip scopeSound;
        public AudioClip scopeSound2;

    // ---- Scene handling ----
    public enum CellSceneType { AutoDetect, Plant, Animal }
    [Header("Scene Kind (Auto uses scene name)")]
    public CellSceneType sceneKind = CellSceneType.AutoDetect;

    [Header("Messages")]
    [TextArea(2,3)] public string plantMessage  = "Now, click on the microscope to take a closer look!";
    [TextArea(2,3)] public string animalMessage = "Great! Let’s see what the animal cell looks like up close.";
    [TextArea(2, 3)] public string defaultMessage = "Great! Let’s see what the cell looks like up close.";
        [TextArea(2, 3)] public string plantMessage2 = "Perfect";
    

    private void OnMouseDown()
    {
        if (!isRotating)
        {
            if (ScopeOutline) ScopeOutline.SetActive(false);
            if (canvasImageBlur) canvasImageBlur.ClearImage();

            StartCoroutine(RotateY());
        }
        else if (allowMultipleClicks)
        {
            StopAllCoroutines();
            StartCoroutine(RotateY());
        }
    }

    private System.Collections.IEnumerator RotateY()
    {
        isRotating = true;
        currentRotation = 0f;

        while (currentRotation < 360f)
        {
            float rotationStep = rotationSpeed * Time.deltaTime;
            transform.Rotate(0f, rotationStep, 0f);
            currentRotation += rotationStep;
            yield return null;
        }

        // Snap Y to nearest whole degree
        Vector3 finalRotation = transform.eulerAngles;
        finalRotation.y = Mathf.Round(finalRotation.y);
        transform.eulerAngles = finalRotation;

        isRotating = false;

        // Scene-specific dialogue
        if (typewriter)
        {
            switch (GetResolvedSceneKind())
            {
                case CellSceneType.Plant:
                    typewriter.StartTypewriter(plantMessage2);
                      audioManager.StopAudio();
                    audioManager.PlayAudio(scopeSound2);
                    yield return new WaitForSeconds(2f);
                    typewriter.StartTypewriter(plantMessage);
                    audioManager.StopAudio();
                    audioManager.PlayAudio(scopeSound);
                    break;
                case CellSceneType.Animal:
                    typewriter.StartTypewriter(animalMessage);
                            audioManager.StopAudio();
                    audioManager.PlayAudio(scopeSound);
                    break;
                default:
                    typewriter.StartTypewriter(defaultMessage);
                                audioManager.StopAudio();
                    audioManager.PlayAudio(scopeSound);
                    break;
            }
        }

        if (microscopeCollider) microscopeCollider.enabled = true;
        if (MicroscopeOutline) MicroscopeOutline.SetActive(true);
    }

    private CellSceneType GetResolvedSceneKind()
    {
        if (sceneKind != CellSceneType.AutoDetect) return sceneKind;

        string n = SceneManager.GetActiveScene().name.ToLowerInvariant();
        if (n.Contains("plant"))  return CellSceneType.Plant;
        if (n.Contains("animal")) return CellSceneType.Animal;
        return CellSceneType.AutoDetect; // fallback → defaultMessage
    }
}
