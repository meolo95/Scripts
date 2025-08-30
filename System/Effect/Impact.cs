using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Impact", menuName = "VFXSO/Impact")]
public class Impact : EffectSO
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
        VFXObjectPool.Instance.VFXPull(name, target, 0, EffectTime, scale);
        Shake();
    }

    public override void Excute(Structure target, bool IsMinus)
    {
        VFXObjectPool.Instance.VFXPull(name, target, IsMinus, EffectTime, scale);
        Shake();
    }

    public override void Excute(Vector3 pos, bool IsMinus)
    {
        VFXObjectPool.Instance.VFXPull(name, pos, IsMinus, EffectTime, scale);
        Shake();
    }
}