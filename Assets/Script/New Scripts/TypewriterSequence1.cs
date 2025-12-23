using System.Collections;

using UnityEngine;

public class TypewriterSequence : MonoBehaviour
{
    [Header("References")]
    public TypewriterEffect typewriter;
    public AudioSource audioSource;

    [Header("Messages")]
    [TextArea(2, 3)] public string message1 = "Let’s begin our observation!";
    [TextArea(2, 3)] public string message2 = "We’ll start with the Plant Cell.";
    [TextArea(2, 3)] public string message3 = "Click on the Plant Cell tab.";

    [Header("Audio Clips")]
    public AudioClip audio1, audio2, audio3;

    [Header("Settings")]
    public bool playOnStart = true;
    public float startDelay = 0f;
    public float delayBetweenMessages1 = 2f;
    public float delayBetweenMessages2 = 2f;

    public GameObject welcomeAudio;
    // public UIButtonGlow buttonGlow;
public GameObject instructionPanel ;
    void Start()
    {
        if (welcomeAudio) welcomeAudio.SetActive(false);
        if (playOnStart) StartCoroutine(PlayMessages());
    }

    public IEnumerator PlayMessages()
    {
        if (typewriter == null)
        {
            Debug.LogWarning("TypewriterEffect reference not assigned.");
            yield break;
        }

        yield return new WaitForSeconds(startDelay);

        // 1️⃣ Message 1
        instructionPanel.SetActive(true);
        PlayAudio(audio1);
        typewriter.StartTypewriter(message1);
        yield return new WaitForSeconds(delayBetweenMessages1);

        // 2️⃣ Message 2
        PlayAudio(audio2);
        typewriter.StartTypewriter(message2);
        yield return new WaitForSeconds(delayBetweenMessages2);

// buttonGlow.GetComponent<UIButtonGlow>().enabled = true;
        // 3️⃣ Message 3
        PlayAudio(audio3);
        typewriter.StartTypewriter(message3);

        // if (welcomeAudio) welcomeAudio.SetActive(true);
    }

    private void PlayAudio(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        // Stop any currently playing clip before starting a new one
        if (audioSource.isPlaying)
            audioSource.Stop();

        audioSource.clip = clip;
        audioSource.Play();
    }
}
