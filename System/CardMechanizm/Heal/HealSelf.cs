using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "HealSelf", menuName = "AbActive/Heal/HealSelf")]
public class HealSelf : Heal
{
    public override void Activate(int num, LineCell target, Structure caster)
    {
    }



    public override void Activate(int num, Structure caster)
    {
        if (!CorruptionCheck(caster))
        {
            EffectActive(caster, caster);
            caster.HealSelf(ReturnNumber(num, caster, caster));
        }
        else
        {
            CorruptionEffectActive(caster, caster);
            caster.GiveBuff(ReturnNumber(num, caster, caster), Buff.Corruption);
        }
    }
}
