using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "HealCells", menuName = "AbActive/Heal/HealCells")]
public class HealCells : Heal
{
    public EffectType eType;

    public override void Activate(int num, LineCell target, Structure caster)
    {


        if (!CorruptionCheck(caster))
        {
            if (eType == EffectType.AllAtOnce)
            {
                EffectActive(target.GetStructure(), caster);
            }
            CellsActivate(eType, num, HealApplyTogether, caster, target);
        }
        else
        {
            if (eType == EffectType.AllAtOnce)
            {
                CorruptionEffectActive(target.GetStructure(), caster);
            }

            CellsActivate(eType, num, Buff.Corruption, BuffApply, caster, target, CorruptionEffect);
        }
    }

    public override void AddActive(int num, LineCell target, Structure caster)
    {
        if (eType == EffectType.AllAtOnce)
        {
            EffectActive(target.GetStructure(), caster);
        }
        CellsActivate(eType, num, Buff.Corruption, BuffApply, caster, target);
    }

}
