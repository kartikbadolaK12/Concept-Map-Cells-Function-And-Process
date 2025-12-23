
   using UnityEngine;
using UnityEngine.UI;

/// Keeps a centered circular PNG ring perfect AND auto-fills the sides with black panels.
[RequireComponent(typeof(RectTransform))]
public class CircularOverlayLayout : MonoBehaviour
{
   [Header("Ring PNG (centered)")]
    public RectTransform circle;       // assign your 'Circle' Image RectTransform
    public bool preserveRaycasts = true;

    [Tooltip("1 = hole diameter equals min(screenW, screenH)")]
    [Range(0.1f, 1.5f)] public float circleScale = 0.8f;

    [Header("Safety overlap (px)")]
    public float verticalPaddingPixels = 4f;   // add a few pixels to TOP/BOTTOM fills
    public float horizontalPaddingPixels = 0f; // usually 0; bump if you see side slivers

    RectTransform topFill, bottomFill, leftFill, rightFill;
    RectTransform root;
    Canvas canvas;

    void Awake()
    {
        root = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        EnsureFills();
        EnsureCircle();
        Layout();
    }

    void OnEnable() => Layout();
    void Update()   => Layout();

    void EnsureCircle()
    {
        if (circle == null)
        {
            var go = new GameObject("Circle", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            circle = go.GetComponent<RectTransform>();
            var img = go.GetComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget  = preserveRaycasts;
        }
        else
        {
            var img = circle.GetComponent<Image>();
            if (img) img.preserveAspect = true;
        }
        circle.anchorMin = circle.anchorMax = new Vector2(0.5f, 0.5f);
        circle.pivot = new Vector2(0.5f, 0.5f);
        circle.anchoredPosition = Vector2.zero;
    }

    void EnsureFills()
    {
        topFill    = CreateFill("Top");
        bottomFill = CreateFill("Bottom");
        leftFill   = CreateFill("Left");
        rightFill  = CreateFill("Right");
    }

    RectTransform CreateFill(string name)
    {
        var t = transform.Find(name) as RectTransform;
        if (!t)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            t = go.GetComponent<RectTransform>();
            var img = go.GetComponent<Image>();
            img.color = Color.black;
            img.raycastTarget = preserveRaycasts;
        }
        return t;
    }

    void Layout()
    {
        if (!root || !circle) return;

        float W = root.rect.width;
        float H = root.rect.height;
        if (W <= 0f || H <= 0f) return;

        // Canvas pixel scaling (so padding stays “pixel-true” with Canvas Scaler)
        float scaleFactor = (canvas && canvas.isRootCanvas) ? canvas.scaleFactor : 1f;
        float vPad = Mathf.Ceil(verticalPaddingPixels / Mathf.Max(scaleFactor, 0.0001f));
        float hPad = Mathf.Ceil(horizontalPaddingPixels / Mathf.Max(scaleFactor, 0.0001f));

        float S = Mathf.Min(W, H);
        float D = Mathf.Clamp(S * circleScale, 1f, 10000f); // ring square size

        // Size the ring
        SetSize(circle, D, D);
        circle.anchoredPosition = Vector2.zero;

        // Base gutter sizes
        float sideW = Mathf.Max((W - D) * 0.5f, 0f);
        float bandH = Mathf.Max((H - D) * 0.5f, 0f);

        // Add overlap padding (extend into circle square slightly)
        float topH    = bandH + vPad;
        float bottomH = bandH + vPad;
        float leftW   = sideW + hPad;
        float rightW  = sideW + hPad;

        // Apply
        SetStretchHAtTop(topFill, topH);
        SetStretchHAtBottom(bottomFill, bottomH);
        SetSide(leftFill,  isRight:false, width:leftW,  height:D + (2f * vPad));   // cover all center band
        SetSide(rightFill, isRight:true,  width:rightW, height:D + (2f * vPad));
    }

    // --- helpers ---
    void SetSize(RectTransform rt, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, w);
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);
    }

    void SetStretchHAtTop(RectTransform rt, float height)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot     = new Vector2(0.5f, 1f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, height);
    }

    void SetStretchHAtBottom(RectTransform rt, float height)
    {
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot     = new Vector2(0.5f, 0f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, height);
    }

    void SetSide(RectTransform rt, bool isRight, float width, float height)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(isRight ? 1f : 0f, 0.5f);
        rt.pivot     = new Vector2(isRight ? 1f : 0f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
    }
}
