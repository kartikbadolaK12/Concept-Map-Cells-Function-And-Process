using System.Collections;
using UnityEngine;
using TMPro;

public class TimedTMPTypewriterManager : MonoBehaviour
{
    [Header("References")]
    public TypewriterEffect typewriter;   // existing typewriter script

    [Header("TMP Text Objects")]
    public TMP_Text[] textObjects;        // assign 5 TMP texts in order

    [Header("Timing Settings")]
    public float startDelay = 0f;
    public float intervalBetweenTexts = 3f; // delay between lines
    public float delay = 3f;

    public int i = 0;
public GameObject instructionPanel;

    void Start()
    {

instructionPanel.SetActive(false);
        TMP_Text currentText = textObjects[i];

           string fullMessage = currentText.text;
   typewriter.StartTypewriter(fullMessage);

        Invoke("Show",delay);

    }
   private void Show()
    {
        if (i + 1 >= textObjects.Length)
            return;
        TMP_Text currentText = textObjects[i + 1];
           currentText.gameObject.SetActive(true);

        
    }
}
