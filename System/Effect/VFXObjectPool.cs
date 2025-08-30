using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Assertions;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UIElements;



public class VFXObjectPool : MonoBehaviour
{
    public static VFXObjectPool Instance;

    [SerializeField] string address;

    Dictionary<string, Stack<GameObject>> Pool = new Dictionary<string, Stack<GameObject>>();

    private VFXList _vfxList;
    private VFXList vfxList => _vfxList ??= AddressableManager.Instance.GetCached<VFXList>(address);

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

#if UNITY_EDITOR
    public void SetVFXList(VFXList editVfxList)
    {
        _vfxList = editVfxList;
    }
#endif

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


    #region

    public GameObject VFXPull(string name, float time)
    {
        if (!Pool.ContainsKey(name))
        {
            Debug.Log("NoContain");
            return null;
        }

        if (Pool[name].Count == 0)
        {
            Debug.Log("CreateObject");
            CreateObj(name);
        }

        GameObject obj = Pool[name].Pop();
        BasicEffect BE = obj.GetComponent<BasicEffect>();
        BE.SetUp(name, time);
        //obj.SetActive(true);

        return obj;
    }

    public GameObject VFXPull(string name, float time, Structure target, Vector3 point)
    {
        if (!Pool.ContainsKey(name))
        {
            Debug.Log("NoContain");
            return null;
        }

        if (Pool[name].Count == 0)
        {
            Debug.Log("CreateObject");
            CreateObj(name);
        }

        GameObject obj = Pool[name].Pop();
        BasicEffect BE = obj.GetComponent<BasicEffect>();
        BE.SetUp(name, time);
        //obj.SetActive(true);

        return obj;
    }

    public GameObject VFXPull(string name, float time, Structure target, Structure caster, EffectSO Impact)
    {
        if (!Pool.ContainsKey(name))
        {
            Debug.Log("NoContain");
            return null;
        }

        if (Pool[name].Count == 0)
        {
            Debug.Log("CreateObject");
            CreateObj(name);
        }

        GameObject obj = Pool[name].Pop();
        //Projectile BE = obj.GetComponent<Projectile>();
        //BE.SetUp(name, time, target, caster, Impact);
        //obj.SetActive(true);

        return obj;
    }

    #endregion

    public GameObject VFXPull(string name, Vector3 position, float time)
    {
        GameObject obj = VFXPull(name, time);
        obj.transform.position = position;
        obj.SetActive(true);
        return obj;

    }

    public GameObject VFXPull(string name, Vector3 position, Quaternion rotation, float time)
    {
        GameObject obj = VFXPull(name, time);
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.SetActive(true);
        return obj;
    }

    public GameObject VFXPull(string name, Vector3 position, bool IsMinus, float time, float scale = 1f)
    {
        GameObject obj = VFXPull(name, time);
        obj.transform.position = position;

        Vector3 tempScale = Vector3.one * scale;

        obj.transform.localScale = tempScale;

        if (obj.GetComponent<BasicEffect>() is EffectDirection direction)
        {

            if (IsMinus)
            {
                Quaternion rot = obj.transform.rotation;
                rot.z = -180;
                obj.transform.rotation = rot;
                IsMinus = true;
            }
            else
            {
                Quaternion rot = obj.transform.rotation;
                rot.z = 0;
                obj.transform.rotation = rot;
                IsMinus = false;
            }
            direction.AddSetUp(IsMinus);
        }
        else
        {
            if (IsMinus)
            {
                //Vector3 currentScale = obj.transform.localScale;
                //float x = currentScale.x;
                //x = Mathf.Abs(x);
                //obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);
                //IsMinus = true;
            }
            else
            {
                //Vector3 currentScale = obj.transform.localScale;
                //float x = currentScale.x;
                //x = Mathf.Abs(x);
                //obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);
                //IsMinus = false;
            }
        }

        obj.SetActive(true);
        return obj;
    }


    public GameObject VFXPull(string name, Vector3 position, float Rotation, float time)
    {
        GameObject obj = VFXPull(name, time);
        obj.transform.position = position;
        obj.transform.rotation = Quaternion.Euler(0, 0, Rotation);
        obj.SetActive(true);
        return obj;
    }


    public GameObject VFXPull(string name, Structure target, float Rotation, float time, float scale = 1f)
    {
        GameObject obj = VFXPull(name, time);
        obj.transform.position = target.gameObject.transform.position;
        obj.transform.rotation = Quaternion.Euler(0, 0, Rotation);

        Vector3 tempScale = Vector3.one * scale;

        obj.transform.localScale = tempScale;

        bool IsMinus;


        if (obj.GetComponent<BasicEffect>() is EffectDirection direction)
        {
            if (target.structureType != StructureType.Enemy)
            {
                Vector3 currentScale = tempScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);
                IsMinus = true;
            }
            else
            {
                Vector3 currentScale = tempScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);
                IsMinus = true;
            }

            direction.AddSetUp(IsMinus);
        }
        else
        {
            if (target.structureType != StructureType.Enemy)
            {
                Vector3 currentScale = tempScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);

                //Quaternion rot = obj.transform.rotation;
                //rot.z = -180;
                //obj.transform.rotation = rot;
                //IsMinus = true;
            }
            else
            {
                Vector3 currentScale = tempScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);

                //Quaternion rot = obj.transform.rotation;
                //rot.z = 0;
                //obj.transform.rotation = rot;
                //IsMinus = false;
            }
        }
        
        obj.SetActive(true);
        return obj;
    }

    public GameObject VFXPullByCaster(string name, Structure caster, float Rotation, float time)
    {
        GameObject obj = VFXPull(name, time);
        obj.transform.position = caster.gameObject.transform.position;
        obj.transform.rotation = Quaternion.Euler(0, 0, Rotation);

        bool IsMinus;


        if (obj.GetComponent<BasicEffect>() is EffectDirection direction)
        {
            if (caster.structureType == StructureType.Enemy)
            {
                Vector3 currentScale = obj.transform.localScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);
                IsMinus = true;
            }
            else
            {
                Vector3 currentScale = obj.transform.localScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);
                IsMinus = true;
            }

            direction.AddSetUp(IsMinus);
        }
        else
        {
            if (caster.structureType == StructureType.Enemy)
            {
                Vector3 currentScale = obj.transform.localScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);

            }
            else
            {
                Vector3 currentScale = obj.transform.localScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);

            }
        }

        obj.SetActive(true);
        return obj;
    }


    public GameObject VFXPull(string name, Structure target, bool IsMinus, float time, float scale = 1f)
    {
        GameObject obj = VFXPull(name, time);


        obj.transform.position = target.gameObject.transform.position;

        Vector3 tempScale = Vector3.one * scale;

        obj.transform.localScale = tempScale;



        if (obj.GetComponent<BasicEffect>() is EffectDirection direction)
        {

            if (IsMinus)
            {
                Quaternion rot = obj.transform.rotation;
                rot.z = -180;
                obj.transform.rotation = rot;
                IsMinus = true;
            }
            else
            {
                Quaternion rot = obj.transform.rotation;
                rot.z = 0;
                obj.transform.rotation = rot;
                IsMinus = false;
            }
            direction.AddSetUp(IsMinus);
        }
        else if (obj.GetComponent<BasicEffect>() is PartsEffect parts)
        {
            if (IsMinus)
            {
                //Quaternion rot = obj.transform.rotation;
                //rot.z = -180;
                //obj.transform.rotation = rot;
                IsMinus = true;

                Vector3 currentScale = obj.transform.localScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);
            }
            else
            {
                //Quaternion rot = obj.transform.rotation;
                //rot.z = 0;
                //obj.transform.rotation = rot;
                IsMinus = false;

                Vector3 currentScale = obj.transform.localScale;
                float x = currentScale.x;
                x = Mathf.Abs(x);
                obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);
            }
        }
        else
        {
            if (IsMinus)
            {
                //Vector3 currentScale = obj.transform.localScale;
                //float x = currentScale.x;
                //x = Mathf.Abs(x);
                //obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);
                //IsMinus = true;
            }
            else
            {
                //Vector3 currentScale = obj.transform.localScale;
                //float x = currentScale.x;
                //x = Mathf.Abs(x);
                //obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);
                //IsMinus = false;
            }
        }


        obj.SetActive(true);
        return obj;
    }



    public GameObject VFXPull(string name, LineCell target, float Rotation, float time)
    {
        GameObject obj = VFXPull(name, time);
        obj.transform.position = target.gameObject.transform.position;
        obj.transform.rotation = Quaternion.Euler(0, 0, Rotation);

        bool IsMinus;

        if (target.row.rowType == RowType.Enemy)
        {
            Vector3 currentScale = obj.transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            //obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);

            Quaternion rot = obj.transform.rotation;
            rot.z = 0;
            obj.transform.rotation = rot;
            IsMinus = false;
        }
        else
        {
            Vector3 currentScale = obj.transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            //obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);

            Quaternion rot = obj.transform.rotation;
            rot.z = -180;
            obj.transform.rotation = rot;
            IsMinus = true;
        }

        if (obj.GetComponent<BasicEffect>() is EffectDirection direction)
        {
            direction.AddSetUp(IsMinus);
        }

        obj.SetActive(true);
        return obj;
    }


    public GameObject VFXPull(string name, Structure caster, Structure target, float Rotation, float time, EffectSO Impact)
    {
        GameObject obj = VFXPull(name, time, target, caster, Impact);
        obj.transform.position = caster.gameObject.transform.position;
        obj.transform.rotation = Quaternion.Euler(0, 0, Rotation);

        if (target.structureType != StructureType.Enemy)
        {
            Vector3 currentScale = obj.transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);
        }
        else
        {
            Vector3 currentScale = obj.transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);
        }

        Projectile BE = obj.GetComponent<Projectile>();
        BE.SetUp(name, time, target, caster, Impact);
        obj.SetActive(true);
        return obj;
    }

    public GameObject VFXPull(string name, Structure caster, Structure target, float Rotation, float time, Vector3 startPoint)
    {
        GameObject obj = VFXPull(name, time);
        obj.transform.rotation = Quaternion.Euler(0, 0, Rotation);

        LaserEffect LE = obj.GetComponent<LaserEffect>();
        if (target.structureType == StructureType.Enemy)
        {
            Debug.Log("ItsEnemy01");
            LE.SetUp(name, time, target, startPoint, true);
        }
        else
        {
            LE.SetUp(name, time, target, startPoint, false);
        }

        obj.SetActive(true);
        return obj;
    }

    public GameObject VFXPull(string name, Structure caster, Structure target, float Rotation, float time, EffectSO Impact, Buff buff)
    {
        GameObject obj = VFXPull(name, time, target, caster, Impact);
        obj.transform.position = caster.gameObject.transform.position;
        obj.transform.rotation = Quaternion.Euler(0, 0, Rotation);
        if (target.structureType != StructureType.Enemy)
        {
            Vector3 currentScale = obj.transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);
        }
        else
        {
            Vector3 currentScale = obj.transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);
        }

        EffectByBuff BE = obj.GetComponent<EffectByBuff>();
        BE.SetUp(name, time, target, caster, Impact, buff);
        obj.SetActive(true);
        return obj;
    }

    public GameObject VFXPull(string name, Structure caster, Structure target, float Rotation, float time, EffectSO Impact, Sprite sprite)
    {
        GameObject obj = VFXPull(name, time, target, caster, Impact);
        obj.transform.position = caster.gameObject.transform.position;
        obj.transform.rotation = Quaternion.Euler(0, 0, Rotation);
        if (target.structureType != StructureType.Enemy)
        {
            Vector3 currentScale = obj.transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            obj.transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);
        }
        else
        {
            Vector3 currentScale = obj.transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            obj.transform.localScale = new Vector3(x, currentScale.y, currentScale.z);
        }

        EffectByBuff BE = obj.GetComponent<EffectByBuff>();
        BE.SetUp(name, time, target, caster, sprite);
        obj.SetActive(true);
        return obj;
    }


    public void Push(GameObject obj, string name)
    {
        Pool[name].Push(obj);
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

}
