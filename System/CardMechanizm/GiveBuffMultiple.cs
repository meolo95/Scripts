using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GiveBuffMultiple", menuName = "AbActive/GiveBuffMultiple")]
public class GiveBuffMultiple : GiveBuff
{
    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        return target.BuffManager.BuffNumber(buff) * input;
    }

    public override int ReturnNumber(int input)
    {
        if (isMinus)
        {
            return InterNumber(input) * -1;
        }
        else
        {
            return InterNumber(input);
        }
    }


    public override void Activate(int num, LineCell target, Structure caster)
    {
        EffectActive(target.GetStructure(), caster);
        BuffApplyByTarget(target, ReturnNumber(num, target.GetStructure(), caster), buff);
    }
}
