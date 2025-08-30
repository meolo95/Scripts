using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class UIEffectManager : MonoBehaviour
{
    public static UIEffectManager Instance;

    [SerializeField] string address;

    private VFXList _vfxList;
    private VFXList vfxList => _vfxList ??= AddressableManager.Instance.GetCached<VFXList>(address);

    Dictionary<string, Stack<GameObject>> Pool = new Dictionary<string, Stack<GameObject>>();




    bool isCreate;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public void Start()
    {
        if (!isCreate)
        {
            Create();
        }
    }

    void Create()
    {
        isCreate = true;
        foreach (var vfx in vfxList.VFXs)
        {
            Stack<GameObject> pools = new Stack<GameObject>();
            Pool[vfx.Name] = pools;
            for (var i = 0; i < vfx.number; i++)
            {
                GameObject thing = Instantiate(vfx.obj);
                thing.name = vfx.Name;
                DontDestroyOnLoad(thing);
                Push(thing, vfx.Name);
            }

        }
    }

    void CreateObj(string name)
    {
        GameObject thing = Instantiate(vfxList.GetVFX(name));
        thing.name = name;
        DontDestroyOnLoad(thing);
        Push(thing, name);
    }

    public void Push(GameObject obj, string name)
    {
        Pool[name].Push(obj);
        DontDestroyOnLoad(obj);
        obj.SetActive(false);
    }

    public GameObject VFXPull(string name, float time)
    {
        if (!Pool.ContainsKey(name))
        {
            return null;
        }

        if (Pool[name].Count == 0)
        {
            Debug.Log("CreateObject");
            CreateObj(name);
        }

        GameObject obj = Pool[name].Pop();
        obj.transform.SetParent(this.transform);
        UIEffect BE = obj.GetComponent<UIEffect>();
        BE.SetUp(name, time);
        //obj.SetActive(true);

        return obj;
    }

    public GameObject VFXPull(string name, Vector3 position, float time)
    {
        GameObject obj = VFXPull(name, time);
        UIEffect BE = obj.GetComponent<UIEffect>();
        BE.rect.position = position;
        obj.SetActive(true);
        return obj;
    }

    public GameObject VFXPull(string name, Vector3 start, Vector3 end, float time)
    {
        GameObject obj = VFXPull(name, time);
        UIEffect BE = obj.GetComponent<UIEffect>();
        //BE.AddSetup(end);
        BE.rect.position = start;
        obj.SetActive(true);
        BE.AddSetup(end);
        return obj;
    }

    public GameObject VFXPull(string name, Vector3 position, int input, float time)
    {
        GameObject obj = VFXPull(name, time);
        UIEffect BE = obj.GetComponent<UIEffect>();

        ParticleSetting PS = obj.GetComponent<ParticleSetting>();
        PS.SetParticle(input);
        BE.rect.position = position;
        obj.SetActive(true);
        return obj;
    }
}
