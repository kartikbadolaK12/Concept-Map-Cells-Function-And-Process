using UnityEngine;
using System.Collections;

public class BiSceneSwitcher : MonoBehaviour
{
    public enum SceneKind { None, Animal, Plant }

    [Header("Prefabs (required)")]
    [Tooltip("Drag your full 'Animal scene' root prefab here.")]
    public GameObject animalPrefab;

    [Tooltip("Drag your full 'Plant scene' root prefab here.")]
    public GameObject plantPrefab;

    [Header("Parent for spawned roots (optional)")]
    [Tooltip("If assigned, spawned instances will be parented here for a tidy hierarchy.")]
    public Transform contentParent;

    [Header("Startup")]
    public SceneKind defaultKind = SceneKind.Plant;
    public bool switchOnStart = true;

    // Runtime
    private GameObject _activeInstance;
    private SceneKind _currentKind = SceneKind.None;
    private bool _isSwitching = false;

    void Start()
    {
        if (switchOnStart)
            SwitchTo(defaultKind);
    }

    // ---- Public API for UI Buttons ----
    public void SwitchToAnimal() => SwitchTo(SceneKind.Animal);
    public void SwitchToPlant()  => SwitchTo(SceneKind.Plant);

    /// <summary>
    /// Switch to the requested kind. Destroys current instance and instantiates a fresh one.
    /// </summary>
    public void SwitchTo(SceneKind target)
    {
        if (_isSwitching) return;
        if (target == SceneKind.None) return;
        if (_currentKind == target && _activeInstance != null) return;

        StartCoroutine(SwitchRoutine(target));
    }

    private IEnumerator SwitchRoutine(SceneKind target)
    {
        _isSwitching = true;

        // 1) Destroy previous instance (if any)
        if (_activeInstance != null)
        {
            Destroy(_activeInstance);
            _activeInstance = null;

            // Let one frame pass so the destroy finalizes before we instantiate the next
            yield return null;
        }

        // 2) Pick prefab
        GameObject prefab = GetPrefabFor(target);
        if (prefab == null)
        {
            Debug.LogError($"BiSceneSwitcher: Missing prefab for {target}. Assign it in the inspector.");
            _isSwitching = false;
            yield break;
        }

        // 3) Instantiate fresh instance (state fully reset)
        _activeInstance = Instantiate(prefab, contentParent ? contentParent : null);
        _activeInstance.name = prefab.name; // cleaner name (no (Clone))

        _currentKind = target;
        _isSwitching = false;
    }

    private GameObject GetPrefabFor(SceneKind kind)
    {
        switch (kind)
        {
            case SceneKind.Animal: return animalPrefab;
            case SceneKind.Plant:  return plantPrefab;
            default:               return null;
        }
    }

    /// <summary>
    /// Force reloading the currently active kind (destroys and re-instantiates).
    /// </summary>
    public void ResetActive()
    {
        if (_currentKind == SceneKind.None) return;
        SwitchTo(_currentKind);
    }

    /// <summary>
    /// Returns the currently active root instance (or null if none).
    /// </summary>
    public GameObject GetActiveInstance() => _activeInstance;

    /// <summary>
    /// Returns which kind is currently active.
    /// </summary>
    public SceneKind GetCurrentKind() => _currentKind;
}
