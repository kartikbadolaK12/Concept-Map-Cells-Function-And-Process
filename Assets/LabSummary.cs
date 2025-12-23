using UnityEngine;

public class LabSummary : MonoBehaviour
{
    public TypewriterEffect typewriterEffect;
    public GameObject text1;
    public AudioManager audioManager;
    public AudioClip audioClip;
    public float delayBeforeText1 = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    audioManager.StopAudio();
       audioManager.PlayAudio(audioClip);
        typewriterEffect.StartTypewriter("Let’s review what you’ve learned!");
        Invoke("ShowText1",delayBeforeText1);
    }

    // Update is called once per frame
private void ShowText1()
    {  audioManager.StopAudio();
        text1.SetActive(true);
    }
}
