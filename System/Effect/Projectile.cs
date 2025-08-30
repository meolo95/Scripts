using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : BasicEffect
{
    public float maxHeight;
    public EffectSO Impact;
    public Structure target;
    public Structure caster;

    public float AfterImpactTime;

    public bool IsTrail;

    public GameObject projectile;
    public GameObject trail;


    public virtual void SetUp(string name, float time, Structure target, Structure caster, EffectSO Impact)
    {
        this.name = name;
        this.time = time;
        this.Impact = Impact;
        this.target = target;
        this.caster = caster;

        if (IsTrail)
        {
            SetOn();
        }
        Move(target, caster);
    }


    

    public override IEnumerator Push(float time)
    {
        if (time == -1)
        {
            yield return null;
        }
        else
        {
            yield return new WaitForSeconds(time);
            Impact.Excute(target, caster);
            if (IsTrail)
            {
                ProjectileSetOff();
            }
            yield return new WaitForSeconds(AfterImpactTime);
            VFXObjectPool.Instance.Push(gameObject, name);
        }
    }

    public virtual void SetOn()
    {
        projectile.SetActive(true);
        trail.SetActive(true);
    }
    public virtual void ProjectileSetOff()
    {
        projectile.SetActive(false);
    }



    public virtual void Move(Structure Target, Structure caster)
    {
    }
}