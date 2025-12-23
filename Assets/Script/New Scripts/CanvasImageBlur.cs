using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Image))]
public class CanvasImageBlur : MonoBehaviour
{
    [Header("Blur Simulation Settings")]
    [Range(0f, 1f)] public float blurredAlpha = 0.6f;
    public float fadeSpeed = 2f;

    private Image image;
    private Color originalColor;

    void Awake()
    {
        image = GetComponent<Image>();
        originalColor = image.color;

        // Start blurred
        SetBlurImmediate(true);
    }
    void Start()
    {
        BlurImage();
    }
    /// <summary>
    /// Instantly sets blur state (without transition)
    /// </summary>
    public void SetBlurImmediate(bool blurred)
    {
        Color c = originalColor;
        c.a = blurred ? blurredAlpha : 1f;
        image.color = c;
    }

    /// <summary>
    /// Smoothly transitions between blurred and clear
    /// </summary>
    public void SetBlur(bool blurred)
    {
        StopAllCoroutines();
        StartCoroutine(FadeToAlpha(blurred ? blurredAlpha : 1f));
    }

    private IEnumerator FadeToAlpha(float targetAlpha)
    {
        float startAlpha = image.color.a;
        float time = 0f;

        while (Mathf.Abs(image.color.a - targetAlpha) > 0.01f)
        {
            time += Time.deltaTime * fadeSpeed;
            float a = Mathf.Lerp(startAlpha, targetAlpha, time);
            image.color = new Color(originalColor.r, originalColor.g, originalColor.b, a);
            yield return null;
        }

        image.color = new Color(originalColor.r, originalColor.g, originalColor.b, targetAlpha);
    }

    // 🔹 Call these from other scripts:
    public void BlurImage() => SetBlur(true);
    public void ClearImage() => SetBlur(false);
}
