using UnityEngine;

public class InstantScaleToOne : MonoBehaviour
{
    [Header("Target Scale")]
    public Vector3 targetScale = Vector3.one;  // Scale to set instantly (default = 1,1,1)

    [Header("Options")]
    public bool scaleOnStart = true;  // Automatically scale when the scene starts

    void Start()
    {
        if (scaleOnStart)
            SetScaleToOne();
    }

    public void SetScaleToOne()
    {
        transform.localScale = targetScale;
    }

    public void ResetScale()
    {
        transform.localScale = Vector3.zero;
    }
}
