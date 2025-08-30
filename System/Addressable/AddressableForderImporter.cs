#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using System.IO;

public static class AddressableForderImporter
{
    [MenuItem("Tools/Addressables/Add Folder to Group")]
    public static void AddFolderToAddressables()
    {
        string folderPath = EditorUtility.OpenFolderPanel("Select Folder to Add to Addressables", "Assets", "");

        if (string.IsNullOrEmpty(folderPath)) return;

        // 프로젝트 상대 경로로 변환
        string relativePath = "Assets" + folderPath.Replace(Application.dataPath, "");

        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("Addressables Settings not found.");
            return;
        }

        string groupName = Path.GetFileName(relativePath);
        var group = settings.FindGroup(groupName) ?? settings.CreateGroup(
            groupName,
            false,
            false,
            false,
            null,
            typeof(BundledAssetGroupSchema),
            typeof(ContentUpdateGroupSchema)
        );

        var guids = AssetDatabase.FindAssets("", new[] { relativePath });

        foreach (var guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            if (Directory.Exists(assetPath)) continue;

            var entry = settings.CreateOrMoveEntry(guid, group);
            entry.address = Path.GetFileNameWithoutExtension(assetPath);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($" 폴더 내 에셋이 그룹 '{groupName}'에 모두 등록되었습니다.");
    }
}
#endif