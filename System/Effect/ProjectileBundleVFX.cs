using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[CreateAssetMenu(fileName = "ProjectileBundleVFX", menuName = "VFXSO/ProjectileBundleVFX")]
public class ProjectileBundleVFX : EffectSO
{
    public float gap;

    public int number;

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
        Sequence seq = DOTween.Sequence();

        for (int i = 0; i < number; i++)
        {
            seq.AppendCallback(() =>
            {
                VFXObjectPool.Instance.VFXPull(name, caster, target, 0, EffectTime, Impact);
            });

            if (i < number - 1)
            {
                seq.AppendInterval(gap);
            }
        }
    }

    
}
