using UnityEngine;
using UnityEngine.SceneManagement;

public class ModelBehaviour : MonoBehaviour
{
    [Header("Typewriter Reference")]
    public TypewriterEffect typewriter;   // Assign in Inspector (UI Text or TMP)
    public GameObject closeButtom;

    [Header("Scene-Specific Messages")]
    [TextArea(2, 3)]
    public string plantCellIntro = "Here’s a closer 3D view of a plant cell. Click on each part to learn its name and function.";

    [TextArea(2, 3)]
    public string animalCellIntro = "Here’s the 3D view of an animal cell. Click on each organelle to find out what it does.";
    [TextArea(2, 3)]
    public string defaultIntro = "Here’s a closer 3D view of a cell. Click on each part to learn its name and function.";
public AudioManager audioManager;
    public AudioClip HereIsSound;
    void Start()
    {
        closeButtom.SetActive(true);
        // Automatically display appropriate intro message
        string sceneName = SceneManager.GetActiveScene().name.ToLower();

        if (sceneName.Contains("plant"))
        {
            ShowInfo(plantCellIntro, 0.5f);
           audioManager.StopAudio();
          audioManager.PlayAudio(HereIsSound);
        }
        else if (sceneName.Contains("animal"))
        {
            ShowInfo(animalCellIntro, 0.5f);
            audioManager.StopAudio();
            audioManager.PlayAudio(HereIsSound);
        }
          
        else
            ShowInfo(defaultIntro, 0.5f);
    }

    /// <summary>
    /// Shows a typewriter message. You can call this externally (e.g., from 3D buttons).
    /// </summary>
    public void ShowInfo(string message, float delay = 0f)
    {
        if (typewriter == null) return;

        // Make sure the text object is active
        if (!typewriter.gameObject.activeInHierarchy)
            typewriter.gameObject.SetActive(true);

        // If a delay is given, run coroutine; otherwise show instantly
        if (delay > 0f)
            StartCoroutine(DelayedType(delay, message));
        else
            typewriter.StartTypewriter(message);
    }

    private System.Collections.IEnumerator DelayedType(float delay, string message)
    {
        yield return new WaitForSeconds(delay);
        if (typewriter != null)
            typewriter.StartTypewriter(message);
    }
}
