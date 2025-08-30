using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseVFX", menuName = "VFXSO/BaseVFX")]
public class BaseVFX : EffectSO
{

    public override float Time
    {
        get
        {
            return time;
        }
    }
    public override void Excute(Structure target, Structure caster)
    {
        VFXObjectPool.Instance.VFXPull(name, target, 0, EffectTime);
        Shake();
    }
    public override void Excute(Structure caster)
    {
        VFXObjectPool.Instance.VFXPull(name, caster, 0, EffectTime);
        Shake();
    }
}