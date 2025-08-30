using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#if UNITY_EDITOR
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
#endif

public class Addressabler : MonoBehaviour
{
#if UNITY_EDITOR
    /// <summary>
    /// 프리팹 리스트를 Addressables 그룹에 자동 등록
    /// </summary>
    public static void AutoRegister(List<GameObject> prefabs, string groupName)
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("AddressableAssetSettings가 존재하지 않습니다.");
            return;
        }

        var group = settings.FindGroup(groupName);
        if (group == null)
        {
            group = settings.CreateGroup(groupName, false, false, false, null, typeof(BundledAssetGroupSchema));
            Debug.Log($"새 Addressables 그룹 생성됨: {groupName}");
        }

        foreach (var prefab in prefabs)
        {
            if (prefab == null) continue;

            string path = UnityEditor.AssetDatabase.GetAssetPath(prefab);
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogWarning($"Asset path를 찾을 수 없음: {prefab.name}");
                continue;
            }

            string guid = AssetDatabase.AssetPathToGUID(path);
            var entry = settings.CreateOrMoveEntry(guid, group);
            entry.address = $"{prefab.name}";
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"총 {prefabs.Count}개의 프리팹이 '{groupName}' 그룹에 주소 'ObjectName' 형식으로 등록되었습니다.");
    }
#endif
}
