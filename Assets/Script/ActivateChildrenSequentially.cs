using UnityEngine;
using System.Collections;

public class ActivateChildrenSequentially : MonoBehaviour
{
    [Header("Timing")]
    public float gapTime = 0.3f;   // Time gap between each child activation

    void Start()
    {
        StartCoroutine(ActivateSequence());
    }

    IEnumerator ActivateSequence()
    {
        // First disable all children
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }

        // Activate one by one
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
            yield return new WaitForSeconds(gapTime);
        }
    }
}
