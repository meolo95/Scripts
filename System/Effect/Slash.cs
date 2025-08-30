using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Slash", menuName = "VFXSO/Slash")]
public class Slash : EffectSO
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
        if (target.isEnemy)
        {
            VFXObjectPool.Instance.VFXPull(name, target, -180, EffectTime);
            Shake();
        }
        else
        {
            VFXObjectPool.Instance.VFXPull(name, target, 0, EffectTime);
            Shake();
        }
    }
}
