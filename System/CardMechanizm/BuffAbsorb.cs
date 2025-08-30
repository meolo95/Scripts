using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "BuffAbsorb", menuName = "AbActive/BuffAbsorb")]
public class BuffAbsorb : GiveBuff
{

    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        if (isMinus)
        {
            return target.BuffManager.BuffNumber(buff) * -input;
        }
        else
        {
            return target.BuffManager.BuffNumber(buff) * input;
        }
    }

    public override void Activate(int num, LineCell target, Structure caster)
    {
        Structure targetStructure = target.GetStructure();

        int targetBuffAmount = targetStructure.BuffManager.BuffNumber(buff);
        int transferAmount = ReturnNumber(num, targetStructure, caster);

        if (!isMinus)
        {
            EffectActive(caster, targetStructure);
        }
        else
        {
            EffectActive(targetStructure, caster);
        }

        // 대상에게서 해당 수치만큼 제거
        if (isMinus)
        {
            targetStructure.GiveBuff(targetBuffAmount, buff);
        }
        else
        {
            targetStructure.GiveBuff(-targetBuffAmount, buff);
        }

        // 시전자에게 해당 수치만큼 부여
        caster.GiveBuff(transferAmount, buff);
    }
}
