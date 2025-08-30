using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Threading.Tasks;
using UnityEngine.ResourceManagement.AsyncOperations;

public class SlotContentSpawner : MonoBehaviour
{
    [SerializeField] private string address;
    [SerializeField] private int initialCount = 30;

    private List<GameObject> slotObjects = new();
    private bool isInitialized = false;

    public List<GameObject> SlotObjects
    {
        get
        {
            // 아직 초기화되지 않았다면 즉시 초기화 수행
            if (!isInitialized)
            {
                EnsureCountSync(initialCount);
            }

            return slotObjects;
        }
    }

    private void Awake()
    {
        //EnsureCountSync(initialCount);
    }



    public void EnsureCountSync(int count)
    {
        //Debug.Log($"[SlotContentSpawner] EnsureCountSync 호출됨. 필요한 슬롯 수: {count}");

        int needed = count - slotObjects.Count;
        if (needed <= 0) return;

        for (int i = 0; i < needed; i++)
        {
            AsyncOperationHandle<GameObject> handle = Addressables.LoadAssetAsync<GameObject>(address);
            handle.WaitForCompletion(); //  동기 대기

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                GameObject obj = Instantiate(handle.Result, transform);
                slotObjects.Add(obj);
            }
            else
            {
                Debug.LogError($"[SlotContentSpawner] Addressable 로딩 실패: {address}");
            }
        }

        isInitialized = true;
    }
}