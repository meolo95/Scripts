using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "HealHeroSkill", menuName = "AbActive/Heal/HealHeroSkill")]
public class HealHeroSkill : Heal
{


    public override int InterNumber(int input, Structure caster)
    {
        return input;
    }
    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        return InterNumber(input, caster);
    }


    public override void Activate(int num, LineCell target, Structure caster)
    {

        if (target.GetStructure() == caster)
        {
            caster.MaxHp += num;
        }
        else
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
        
    }

}
