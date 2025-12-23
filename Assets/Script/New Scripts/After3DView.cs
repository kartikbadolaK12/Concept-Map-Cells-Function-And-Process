using System.Collections;
using UnityEngine;

public class After3DView : MonoBehaviour
{
 [Header("References")]
    public TypewriterEffect typewriter;  // Assign your TypewriterEffect component

    [Header("Messages")]
    [TextArea(2, 3)] public string firstMessage = "Unlike plant cells, animal cells don’t have a cell wall or chloroplasts.Instead, they depend on mitochondria to produce energy.";
    [TextArea(2, 3)] public string secondMessage = "The cell membrane keeps everything inside, and the nucleus directs all the cell’s activities.";

    [Header("Audio Clips (Optional)")]
public AudioManager audioManager;
    public AudioClip firstAudio;
    public AudioClip secondAudio;

    [Header("Settings")]
    public float delayBetweenMessages = 11f;  // seconds between first & second message
    public float delayBetweenMessages2 = 8f; 
public GameObject labsummary;
    public GameObject microscopeOverlay;
    private void Start()
    {
        microscopeOverlay.SetActive(true);
          typewriter.StartTypewriter(firstMessage);
        audioManager.StopAudio();
        audioManager.PlayAudio(firstAudio);

        StartCoroutine(PlayMessages());
            StartCoroutine(ShowLabSummary());
    }

 IEnumerator PlayMessages()
    {
     

  

        yield return new WaitForSeconds(delayBetweenMessages);

       audioManager.StopAudio();
        audioManager.PlayAudio(secondAudio);
        typewriter.StartTypewriter(secondMessage);
    }

    IEnumerator ShowLabSummary()
    {
        yield return new WaitForSeconds(delayBetweenMessages + delayBetweenMessages2);
        labsummary.SetActive(true);
             microscopeOverlay.SetActive(false);
    }
}
