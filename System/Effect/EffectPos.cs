using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EffectPos", menuName = "VFXSO/EffectPos")]
public class EffectPos : EffectSO
{

    public override float Time
    {
        get
        {
            return time;
        }
    }
    public override void Excute(Vector3 pos)
    {
        VFXObjectPool.Instance.VFXPull(name, pos, 0, EffectTime);
        Shake();
    }
}
