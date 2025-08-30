using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffEffect", menuName = "VFXSO/BuffEffect")]
public class BuffEffect : EffectSO
{
    public EffectSO Impact;

    public override float Time
    {
        get
        {
            return time;
        }
    }
    public override void Excute(Structure target, Structure caster, Buff buff)
    {
        VFXObjectPool.Instance.VFXPull(name, caster, target, 0, EffectTime, Impact, buff);
    }
}