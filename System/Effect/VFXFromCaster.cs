using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "VFXFromCaster", menuName = "VFXSO/VFXFromCaster")]
public class VFXFromCaster : EffectSO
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
        VFXObjectPool.Instance.VFXPullByCaster(name, caster, 0, EffectTime);
        Shake();
    }
}