using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class TypewriterEffect : MonoBehaviour
{
    [Header("Text Target")]
    public TMP_Text tmpText; // Auto-filled if left null

    [Header("Typing Speed (Characters per Second)")]
    [Range(1f, 100f)]
    public float charactersPerSecond = 40f; // Base typing speed

    [Header("Timing Options")]
    public bool useUnscaledTime = false; // Ignores timeScale if truescript using System.Collections; using UnityEngine; using UnityEngine.UI; using TMPro; // optional if you use TextMeshPro public class TypewriterEffect : MonoBehaviour { [Header("Text Target")] // public Text uiText; // For standard UnityEngine.UI.Text public TMP_Text tmpText; // Optional: For TextMeshPro [Header("Settings")] [Range(0.001f, 0.2f)] public float typeSpeed = 0.03f; // Delay between each character public bool playOnAwake = false; [TextArea] public string startText; [Header("Optional Effects")] // public AudioSource typeSound; // optional: play small tick/click each letter public bool randomPitch = true; public Vector2 pitchRange = new Vector2(0.9f, 1.1f); private Coroutine typeRoutine; public TypewriterEffect typewriter; void Start() { // typewriter.StartTypewriter("Let’s begin our observation! We’ll start with the plant cell. Drag the Plant Cell slide under the microscope."); } void Awake() { // If both text types exist, TMP will take priority if (!tmpText) { tmpText = GetComponent<TMP_Text>(); } if (playOnAwake && !string.IsNullOrEmpty(startText)) StartTypewriter(startText); } /// <summary> /// Starts the typewriter effect for the given string. /// </summary> public void StartTypewriter(string message) { // Stop any running effect if (typeRoutine != null) StopCoroutine(typeRoutine); typeRoutine = StartCoroutine(TypeText(message)); } /// <summary> /// Typewriter coroutine. /// </summary> IEnumerator TypeText(string message) { // clear first if (tmpText) tmpText.text = ""; foreach (char c in message) { if (tmpText) tmpText.text += c; // optional typing sound // if (typeSound) // { // if (randomPitch) // typeSound.pitch = Random.Range(pitchRange.x, pitchRange.y); // typeSound.PlayOneShot(typeSound.clip); // } yield return new WaitForSeconds(typeSpeed); } typeRoutine = null; } /// <summary> /// Instantly show full text (skip typing). /// </summary> public void ShowFullText(string message) { if (typeRoutine != null) { StopCoroutine(typeRoutine); typeRoutine = null; } if (tmpText) tmpText.text = message; } }
    public bool skipWhitespaceDelay = true; // Skip delay for spaces/newlines
    public float punctuationPauseMultiplier = 3f; // Pause for . , ! ?

    [Header("Rich Text Support")]
    public bool supportRichTextTags = true; // Don’t type <b></b> one char at a time

    [Header("Auto Start")]
    public bool playOnAwake = false;
    [TextArea] public string startText;

    [Header("Events")]
    public UnityEvent onStartTyping;
    public UnityEvent onComplete;

    private Coroutine typeRoutine;

    void Awake()
    {
        if (!tmpText)
            tmpText = GetComponent<TMP_Text>();

        if (playOnAwake && !string.IsNullOrEmpty(startText))
            StartTypewriter(startText);
    }

    public void StartTypewriter(string message)
    {
        if (typeRoutine != null)
            StopCoroutine(typeRoutine);

        typeRoutine = StartCoroutine(TypeText(message ?? ""));
        onStartTyping?.Invoke();
    }

    public void ShowFullText(string message)
    {
        if (typeRoutine != null)
            StopCoroutine(typeRoutine);

        if (tmpText)
            tmpText.text = message ?? "";

        onComplete?.Invoke();
    }

    IEnumerator TypeText(string message)
    {
        if (!tmpText)
            yield break;

        tmpText.text = "";
        StringBuilder visible = new StringBuilder();
        int i = 0;

        float baseDelay = 1f / Mathf.Max(1f, charactersPerSecond);

        while (i < message.Length)
        {
            char c = message[i];

            // Handle <tags>
            if (supportRichTextTags && c == '<')
            {
                int tagEnd = message.IndexOf('>', i);
                if (tagEnd >= 0)
                {
                    visible.Append(message, i, tagEnd - i + 1);
                    tmpText.text = visible.ToString();
                    i = tagEnd + 1;
                    continue;
                }
            }

            // Add character
            visible.Append(c);
            tmpText.text = visible.ToString();

            // Calculate delay
            float delay = 0f;
            if (!(skipWhitespaceDelay && char.IsWhiteSpace(c)))
            {
                bool isPunct = (c == '.' || c == '!' || c == '?' || c == ',');
                delay = baseDelay * (isPunct ? punctuationPauseMultiplier : 1f);
            }

            if (delay > 0f)
            {
                if (useUnscaledTime) yield return new WaitForSecondsRealtime(delay);
                else yield return new WaitForSeconds(delay);
            }
            else
            {
                yield return null;
            }

            i++;
        }

        typeRoutine = null;
        onComplete?.Invoke();
    }
}
