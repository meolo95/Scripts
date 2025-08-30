using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor.AddressableAssets;
#endif

using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "AddressList", menuName = "Scriptable Object/AddressList")]
public class AddressList : ScriptableObject
{
    public List<AddressGroup> groups;


#if UNITY_EDITOR
    [ContextMenu("Addressables 동기화")]
    public void SyncFromAddressables()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("AddressableAssetSettings not found.");
            return;
        }

        groups = new List<AddressGroup>();

        foreach (var group in settings.groups)
        {
            if (group == null || group.entries == null) continue;

            AddressGroup addressGroup = new AddressGroup
            {
                groupName = group.Name,
                addresses = new List<string>()
            };

            foreach (var entry in group.entries)
            {
                if (entry == null || string.IsNullOrEmpty(entry.address)) continue;
                addressGroup.addresses.Add(entry.address);
            }

            if (addressGroup.addresses.Count > 0)
            {
                groups.Add(addressGroup);
            }
        }

        Debug.Log("AddressList 동기화 완료: " + groups.Count + "개 그룹");
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
    }
#endif

}

[System.Serializable]
public class AddressGroup
{
    public string groupName;
    public List<string> addresses;
}