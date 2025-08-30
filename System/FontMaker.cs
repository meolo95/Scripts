#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using TMPro;

public class FontChangerEditor : EditorWindow
{
    public GameObject prefab; // 드래그 앤 드롭할 프리팹
    public TMP_FontAsset newFont; // 변경할 폰트

    [MenuItem("Tools/Font Changer")]
    public static void ShowWindow()
    {
        GetWindow<FontChangerEditor>("Font Changer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Change Font for Prefab", EditorStyles.boldLabel);

        prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", prefab, typeof(GameObject), false);
        newFont = (TMP_FontAsset)EditorGUILayout.ObjectField("New Font", newFont, typeof(TMP_FontAsset), false);

        if (GUILayout.Button("Apply Font Change") && prefab != null && newFont != null)
        {
            ApplyFontChange();
        }
    }

    private void ApplyFontChange()
    {
        // Create a prefab instance
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);

        if (instance != null)
        {
            // Find all TextMeshPro components in the prefab
            TextMeshPro[] texts = instance.GetComponentsInChildren<TextMeshPro>(true);

            foreach (TextMeshPro text in texts)
            {
                text.font = newFont; // 폰트 변경
            }

            // Apply changes to the prefab
            PrefabUtility.ApplyPrefabInstance(instance, InteractionMode.UserAction);
            DestroyImmediate(instance); // Clean up
        }
    }
}

#endif