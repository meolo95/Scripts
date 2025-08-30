#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
#endif

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AddressableManager : MonoBehaviour
{
    public static AddressableManager Instance { get; private set; }

    private Dictionary<string, UnityEngine.Object> cache = new();

    [System.Serializable]
    public class PreloadGroup
    {
        public string groupName;
        public List<string> addresses = new();
    }

    [SerializeField]
    private List<PreloadGroup> preloadGroups = new();


    [SerializeField]
    private List<PreloadGroup> sceneLoadGroups = new(); // 로딩씬 전용

    private async void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public async Task PreloadAll()
    {
        var tasks = new List<Task>();

        foreach (var group in preloadGroups)
        {
            foreach (var address in group.addresses)
            {
                if (cache.ContainsKey(address)) continue;

                tasks.Add(LoadAndCache(address));
            }
        }

        await Task.WhenAll(tasks);

        Debug.Log($"[AddressableManager] 병렬 프리로드 완료: {cache.Count}개 로드됨");
    }

    private async Task LoadAndCache(string address)
    {
        var handle = Addressables.LoadAssetAsync<UnityEngine.Object>(address);
        await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            cache[address] = handle.Result;
        }
        else
        {
            Debug.LogError($"[AddressableManager] Failed to load: {address}");
        }
    }


    /// <summary>
    /// 지정된 타입 T의 주소들을 모두 로딩합니다.
    /// </summary>
    public async Task PreloadGroupAsync(string groupName)
    {
        var group = sceneLoadGroups.Find(g => g.groupName == groupName);
        if (group == null)
        {
            Debug.LogWarning($"[PreloadGroupAsync] 그룹 {groupName}이 없습니다.");
            return;
        }

        foreach (var address in group.addresses)
        {
            if (cache.ContainsKey(address)) continue;

            var handle = Addressables.LoadAssetAsync<UnityEngine.Object>(address);
            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                cache[address] = handle.Result;
                Debug.Log($"[PreloadGroup:{groupName}] {address} 로드됨");
            }
            else
            {
                Debug.LogError($"[PreloadGroup:{groupName}] {address} 로드 실패");
            }
        }
    }

    public async Task<T> LoadAsync<T>(string address) where T : UnityEngine.Object
    {
        if (cache.TryGetValue(address, out var existing))
            return existing as T;

        var handle = Addressables.LoadAssetAsync<T>(address);
        await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            var result = handle.Result;
            cache[address] = result;
            return result;
        }

        Debug.LogError($"[AddressableManager] Failed to load: {address}");
        return null;
    }

    public T GetCached<T>(string address) where T : UnityEngine.Object
    {
        if (cache.TryGetValue(address, out var result))
            return result as T;
        return null;
    }

    public void Release(string address)
    {
        if (cache.TryGetValue(address, out var obj))
        {
            Addressables.Release(obj);
            cache.Remove(address);
        }
    }

    public void ClearAll()
    {
        foreach (var obj in cache.Values)
        {
            Addressables.Release(obj);
        }
        cache.Clear();
    }


    public bool IsCached(string address)
    {
        return cache.ContainsKey(address);
    }

    // 외부에서 로드한 객체를 수동으로 캐시에 저장
    public void Cache(string address, UnityEngine.Object obj)
    {
        if (!cache.ContainsKey(address))
            cache[address] = obj;
    }


#if UNITY_EDITOR
    [ContextMenu("Addressables 그룹 기반 프리로드 동기화")]
    public void SyncPreloadGroupsFromAddressables()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("AddressableAssetSettings not found.");
            return;
        }

        Dictionary<string, List<string>> groupToAddresses = new();

        foreach (var group in settings.groups)
        {
            if (group == null || group.entries == null) continue;

            if (!groupToAddresses.ContainsKey(group.Name))
                groupToAddresses[group.Name] = new List<string>();

            foreach (var entry in group.entries)
            {
                if (entry == null || string.IsNullOrEmpty(entry.address)) continue;
                groupToAddresses[group.Name].Add(entry.address);
            }
        }

        preloadGroups = new List<PreloadGroup>();

        foreach (var kvp in groupToAddresses)
        {
            preloadGroups.Add(new PreloadGroup
            {
                groupName = kvp.Key,
                addresses = kvp.Value
            });
        }

        Debug.Log($"프리로드 그룹 동기화 완료: {preloadGroups.Count}개 그룹");
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
    }
#endif
}