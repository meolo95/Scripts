using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileVFX", menuName = "VFXSO/ProjectileVFX")]
public class ProjectileVFX : EffectSO
{

    public EffectSO Impact;

    public override float Time
    {
        get
        {
            return time;
        }
    }
    public override void Excute(Structure target, Structure caster)
    {
        VFXObjectPool.Instance.VFXPull(name, caster, target, 0, EffectTime, Impact);
    }

    
}
