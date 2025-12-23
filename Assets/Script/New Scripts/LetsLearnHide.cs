using System.Collections;
using UnityEngine;

public class LetsLearnHide : MonoBehaviour
{
    public TypewriterEffect typewriterEffect;
    public string message = "Let’s learn about the animal cell!";
    public float delayBeforeMessage = 3f;
    public GameObject instructionPanel;
    public AudioManager audioManager;
public AudioClip audioClip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(HideTextAfterDelay(delayBeforeMessage));
    }

 IEnumerator HideTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        instructionPanel.SetActive(true);
        audioManager.PlayAudio(audioClip);
        typewriterEffect.StartTypewriter(message);
    }
}
