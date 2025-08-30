using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Heal", menuName = "AbActive/Heal/Heal")]
public class Heal : AbActive
{

    public EffectSO CorruptionEffect;

    public bool isPercent;

    public override int InterNumber(int input, Structure caster)
    {
        return input;
    }
    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        if (isPercent)
        {
            return target.MaxHp * input / 100;
        }
        return InterNumber(input, target);
    }


    public override void Activate(int num, LineCell target, Structure caster)
    {
        if (!CorruptionCheck(caster))
        {
            EffectActive(target.GetStructure(), caster);
            target.GetStructure().HealSelf(ReturnNumber(num, target.GetStructure(), caster));
        }
        else
        {
            AddActive(num, target, caster);
        }
    }

    public virtual void AddActive(int num, LineCell target, Structure caster)
    {
        CorruptionEffectActive(target.GetStructure(), caster);
        BuffApply(target, num, Buff.Corruption);
    }

    public bool CorruptionCheck(Structure caster)
    {
        if (caster.BuffManager.BuffNumber(Buff.BlessingOfCorruption) != 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void CorruptionEffectActive(Structure target, Structure caster)
    {
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => CorruptionEffect.Excute(target, caster), CorruptionEffect.Time);
    }
}
