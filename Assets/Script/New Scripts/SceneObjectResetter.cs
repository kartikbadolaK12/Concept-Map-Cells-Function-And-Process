using UnityEngine;
using System.Collections.Generic;

public class SceneObjectResetter : MonoBehaviour
{
    private class ObjectState
    {
        public Transform transform;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public bool active;
    }

    private List<ObjectState> originalStates = new List<ObjectState>();

    void Start()
    {
        // Store the initial state of this object and all its children
        SaveInitialStates(transform);
    }

    private void SaveInitialStates(Transform parent)
    {
        foreach (Transform child in parent)
        {
            originalStates.Add(new ObjectState
            {
                transform = child,
                position = child.position,
                rotation = child.rotation,
                scale = child.localScale,
                active = child.gameObject.activeSelf
            });

            // Recursively include deeper children
            SaveInitialStates(child);
        }
    }

    public void ResetSceneObjects()
    {
        foreach (var obj in originalStates)
        {
            if (obj.transform == null) continue; // skip deleted objects

            obj.transform.position = obj.position;
            obj.transform.rotation = obj.rotation;
            obj.transform.localScale = obj.scale;
            obj.transform.gameObject.SetActive(obj.active);
        }

        Debug.Log($"{name} and all its children reset to initial state.");
    }
}
