using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetBuff", menuName = "AbActive/GetBuff")]
public class GetBuff : AbActive
{
    public bool isMinus;
    public Buff buff;

    public override int InterNumber(int input)
    {
        return input;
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


    public override void Activate(int num, Structure caster)
    {
        EffectActive(caster, caster);
        caster.GiveBuff(ReturnNumber(num), buff);
    }
}

