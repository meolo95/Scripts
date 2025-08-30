#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using TMPro;
using System.Collections.Generic;

public class ChangeTMPFontInPrefabList : EditorWindow
{
    [MenuItem("Tools/Change TMP Font (Prefab List Only)")]
    public static void ShowWindow()
    {
        GetWindow<ChangeTMPFontInPrefabList>("Change TMP Font (Prefabs Only)");
    }

    private TMP_FontAsset newFont;
    [SerializeField] private List<GameObject> targetPrefabs = new List<GameObject>();

    private SerializedObject so;
    private SerializedProperty prefabListProp;

    private void OnEnable()
    {
        so = new SerializedObject(this);
        prefabListProp = so.FindProperty("targetPrefabs");
    }

    private void OnGUI()
    {
        GUILayout.Label("Change TMP Fonts in Prefabs Only", EditorStyles.boldLabel);
        newFont = (TMP_FontAsset)EditorGUILayout.ObjectField("New TMP Font", newFont, typeof(TMP_FontAsset), false);

        so.Update();
        EditorGUILayout.PropertyField(prefabListProp, true);
        so.ApplyModifiedProperties();

        if (GUILayout.Button("Apply Font To Prefabs"))
        {
            ApplyFontToPrefabs();
        }
    }

    private void ApplyFontToPrefabs()
    {
        if (newFont == null)
        {
            Debug.LogWarning("Please assign a TMP_FontAsset.");
            return;
        }

        foreach (var prefab in targetPrefabs)
        {
            if (prefab == null)
                continue;

            string prefabPath = AssetDatabase.GetAssetPath(prefab);
            if (string.IsNullOrEmpty(prefabPath))
            {
                Debug.LogWarning($"Skipping {prefab.name}: Not a prefab asset.");
                continue;
            }

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);

            int changed = 0;

            foreach (var tmp in instance.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                tmp.font = newFont;
                EditorUtility.SetDirty(tmp);
                changed++;
            }

            foreach (var tmp in instance.GetComponentsInChildren<TextMeshPro>(true))
            {
                tmp.font = newFont;
                EditorUtility.SetDirty(tmp);
                changed++;
            }

            PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            GameObject.DestroyImmediate(instance);

            Debug.Log($" {prefab.name} ? 폰트 교체 완료 (변경된 컴포넌트 수: {changed})");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log(" 모든 프리팹 처리 완료.");
    }
}

#endif