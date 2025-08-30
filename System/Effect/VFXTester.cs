using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXTester : MonoBehaviour
{
    public new string name;

    public Buff buff;

    public Transform pos1;
    public Transform pos2;

    public float EffectTime;
    public float Time;


    public EffectSO Projectile;

    public EffectSO Impact;



    public Structure caster;
    public Structure target;

    public string[] names;

    public Vector3 laserPoint;

    int count;

#if UNITY_EDITOR
    [SerializeField] VFXList editorVfxList;
#endif

    private void Awake()
    {
        //AddressableManager.Instance.PreloadAll();
    }
    private void Start()
    {
#if UNITY_EDITOR
        VFXObjectPool.Instance.SetVFXList(editorVfxList);
#endif
    }

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Impact.Excute(target);
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            Impact.Excute(target, target.isEnemy);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            Impact.Excute(target, target);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            Projectile.Excute(target, caster);
        }


        if (Input.GetKeyDown(KeyCode.I))
        {
            //VFXObjectPool.Instance.VFXPull(names[count], target, 0, EffectTime);
            VFXObjectPool.Instance.VFXPull(names[count], caster, target, 0, EffectTime, laserPoint);
            count++;
            if (count >= names.Length)
            {
                count = 0;
            }
        }

        if (Input.GetKeyDown(KeyCode.U))
        {
            VFXObjectPool.Instance.VFXPull(name, caster, target, 0, EffectTime, laserPoint);
        }

    }
}
