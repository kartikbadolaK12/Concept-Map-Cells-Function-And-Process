using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene1FirstTimeChecker : MonoBehaviour
{
    [Header("Objects in Scene 1")]
    public GameObject firstTimeObject;  // show only the first time Scene1 is opened
    public GameObject repeatObject;     // show after the first time

    [Header("Debug (optional)")]
    public bool resetOnPlay = false; // reset PlayerPrefs for testing in editor

    private const string Scene1VisitedKey = "Scene1_HasVisited";

    void Start()
    {
        // Optionally reset (for testing)
        if (resetOnPlay)
            PlayerPrefs.DeleteKey(Scene1VisitedKey);

        // Check if this scene has been opened before
        bool hasVisited = PlayerPrefs.GetInt(Scene1VisitedKey, 0) == 1;

        if (!hasVisited)
        {
            // ✅ First time entering Scene1
            if (firstTimeObject) firstTimeObject.SetActive(true);
            if (repeatObject) repeatObject.SetActive(false);

            // Remember that Scene1 has been opened once
            PlayerPrefs.SetInt(Scene1VisitedKey, 1);
            PlayerPrefs.Save();
        }
        else
        {
            // ✅ Second time or later
            if (firstTimeObject) firstTimeObject.SetActive(false);
            if (repeatObject) repeatObject.SetActive(true);
        }
    }
}
