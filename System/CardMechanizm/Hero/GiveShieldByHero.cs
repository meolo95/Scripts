using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GiveShieldByHero", menuName = "AbActive/GiveShieldByHero")]
public class GiveShieldByHero : Shield
{

    public int addNumber;

    public override int InterNumber(int input, Structure caster)
    {
        return input + StageManager.Instance.activeInformation.heroSkillUseCount * addNumber;
    }

    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        return target.ShieldCalculation(InterNumber(input, caster));
    }
    public override void Activate(int num, LineCell target, Structure caster)
    {
        EffectActive(target.GetStructure(), caster);

        ShieldEffect(target.GetStructure(), caster);


        ShieldApply(target, num, caster);

        StageManager.Instance.activeInformation.heroSkillUseCount++;
    }


}

