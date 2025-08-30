using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu (fileName = "ChargingVFX", menuName = "VFXSO/ChargingVFX")]
public class ChargingVFX : EffectSO
{

    public override float Time
    {
        get
        {
            return time;
        }
    }
    public EffectSO Impact;

    public override void Excute(Structure target, Structure caster)
    {
        VFXObjectPool.Instance.VFXPull(name, caster, target, 0, EffectTime, Impact);
    }
}
