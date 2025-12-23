using UnityEngine;

public class RepeatingObject : MonoBehaviour
{
 
    public GameObject instructionPanel;
    public TypewriterEffect typewriterEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        instructionPanel.SetActive(true);
        // typewriterEffect.StartTypewriter("Let’s begin our observation! We’ll start with the plant cell. Drag the Plant Cell slide under the microscope.");
                typewriterEffect.StartTypewriter("Let’s begin our observation! We’ll start with the plant cell.");


    }
}
