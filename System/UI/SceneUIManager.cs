using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SceneUIManager : MonoBehaviour
{
    public static SceneUIManager Instance { get; private set; }

    


    private Dictionary<string, GameObject> uiObjects = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Setup();

    }

    public void Setup()
    {
        var keyUIs = FindObjectsOfType<UIKey>(includeInactive: true);
        foreach (var keyUI in keyUIs)
        {
            if (!uiObjects.ContainsKey(keyUI.Key))
            {
                uiObjects.Add(keyUI.Key, keyUI.gameObject);
            }
            else
            {
                Debug.LogWarning($"[SceneUIManager] 중복된 UI 키: {keyUI.Key}");
            }
        }
    }

    public GameObject GetUI(string key)
    {
        uiObjects.TryGetValue(key, out var go);
        return go;
    }

    public T GetUI<T>(string key) where T : Component
    {
        if (uiObjects.TryGetValue(key, out var go))
        {
            return go.GetComponent<T>();
        }
        return null;
    }
}
