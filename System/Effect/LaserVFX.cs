using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "LaserVFX", menuName = "VFXSO/LaserVFX")]
public class LaserVFX : EffectSO
{

    public override float Time
    {
        get
        {
            return time;
        }
    }
    public override void Excute(Structure caster, Structure target, Vector3 pos)
    {
        VFXObjectPool.Instance.VFXPull(name, caster, target, 0, EffectTime, pos);
        Shake();
    }
}
