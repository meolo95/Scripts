using DamageNumbersPro;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Objects
{
    public string Name;
    public GameObject obj;
    public int Count;
}

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance = null;

    [SerializeField] List<Objects> objects = new List<Objects>();

    Dictionary<string, Queue<GameObject>> Pool = new Dictionary<string, Queue<GameObject>>();
    List<GameObject> activeObjects = new List<GameObject>();

    Popcon popcon = new Popcon();

    public DamageNumber damageNumber;

    bool isCreate;

    private void Awake()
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
        if (!isCreate)
        {
            Create();
        }
    }

    void Create()
    {
        isCreate = true;
        foreach (var obj in objects)
        {
            Queue<GameObject> pools = new Queue<GameObject>();
            Pool[obj.Name] = pools;
            for (var i = 0; i < obj.Count; i++)
            {
                GameObject thing = Instantiate(obj.obj);
                thing.name = obj.Name;
                DontDestroyOnLoad (thing);
                Push(thing, obj.Name);
            }

        }
    }

    GameObject CreateNew(string name)
    {
        foreach (var obj in objects)
        {
            if (obj.Name == name)
            {
                GameObject thing = Instantiate(obj.obj);
                thing.name = name;
                DontDestroyOnLoad(thing);
                return thing;
            }
        }

        Debug.LogError($"[ObjectPool] '{name}'에 해당하는 프리팹이 objects 리스트에 없습니다.");
        return null;
    }

    public GameObject Pull(string name)
    {
        if (!Pool.ContainsKey(name))
        {
            Debug.Log("NoContain");
            return null;
        }

        while (Pool[name].Count > 0)
        {
            GameObject obj = Pool[name].Dequeue();
            if (activeObjects.Contains(obj))
            {
                Debug.LogWarning($"[중복 Pull 방지] {obj.name}은 아직 사용 중. 건너뜀");
                continue;
            }

            activeObjects.Add(obj);
            return obj;
        }



        return CreateNew(name);
    }
    public GameObject Pull(string name, Vector3 position)
    {
        GameObject obj = Pull(name);
        obj.transform.position = position;
        obj.SetActive(true);
        return obj;
    }

    public GameObject Pull(string name, Vector3 position, Quaternion rotation)
    {
        GameObject obj = Pull(name);
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.SetActive(true);
        return obj;
    }
    public GameObject Pull(string name, Vector3 position, Vector3 scale, Quaternion rotation)
    {
        GameObject obj = Pull(name);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.transform.rotation = rotation;
        obj.SetActive(true);
        return obj;
    }
    public GameObject Pull(string name, Vector3 position, Quaternion rotation, Transform parent)
    {
        GameObject obj = Pull(name);
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.transform.parent = parent;
        obj.transform.localScale = Vector3.one;
        obj.SetActive(true);
        return obj;
    }


    public GameObject PullUI(string name, Vector2 anchoredPos, Quaternion rotation, RectTransform parent)
    {
        GameObject obj = Pull(name);
        RectTransform rect = obj.GetComponent<RectTransform>();

        if (rect == null)
        {
            Debug.LogError("Object pulled is not a RectTransform: " + name);
            return null;
        }

        rect.SetParent(parent, false); // maintain UI layout
        rect.anchoredPosition = anchoredPos;
        rect.localRotation = rotation;
        rect.localScale = Vector3.one;
        obj.SetActive(true);
        return obj;
    }

    public GameObject Pull(string name, Vector3 position, Quaternion rotation, RectTransform parent)
    {
        GameObject obj = Pull(name);
        RectTransform objRect = obj.GetComponent<RectTransform>();
        objRect.anchoredPosition = position;
        objRect.rotation = rotation;
        objRect.parent = parent;
        obj.SetActive(true);
        return obj;
    }

    public GameObject Pull(string name, Transform parent)
    {
        GameObject obj = Pull(name);
        obj.transform.parent = parent;
        obj.transform.localScale = Vector3.one;
        obj.SetActive(true);
        return obj;
    }

    public GameObject Pull(string name, Trs trs)
    {
        GameObject obj = Pull(name);
        obj.transform.position = trs.pos;
        obj.transform.rotation = trs.rot;
        obj.transform.localScale = trs.scl;
        obj.SetActive(true);
        //popcon.Poping(obj);
        return obj;
    }




    public void Push(GameObject obj, string name)
    {
        activeObjects.Remove(obj);
        Pool[name].Enqueue(obj);
        //obj.transform.parent = null;
        obj.transform.SetParent(null);
        DontDestroyOnLoad(obj);
        obj.SetActive(false);
    }
    public void Push(GameObject obj, string name, Vector3 position)
    {
        Push(obj, name);
        obj.transform.position = position;
    }
    public void Push(GameObject obj, string name, Vector3 position, Quaternion rotation)
    {
        Push(obj, name);
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        
    }

    public void PushAll()
    {
        foreach (var obj in activeObjects.ToArray()) // Use ToArray to avoid modification during iteration
        {
            Push(obj, obj.name);
        }
        activeObjects.Clear();
    }


    
}


public class Popcon
{
    public void Poping(GameObject obj)
    {
        obj.transform.DOMove(Utils.RandomPos(4, 3, 1, 1), 1f).SetEase(Ease.OutExpo);

        //obj.transform.DOPunchPosition(Utils.RandomPos(4, 3, 2, 1), 0.5f, 0, 1);
    }
}