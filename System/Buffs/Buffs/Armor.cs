using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Armor", menuName = "BuffSO/Armor")]
public class Armor : PowerBuff
{
    public EffectSO addEffect;
    public override Buff buff
    {
        get { return Buff.Armor; }
    }
    protected override int ActNum(int input)
    {
        output = input + Number;
        return output;
    }

    public override int GiveBuff(int input)
    {
        Number += input;

        if (input < 0)
        {
            EffectActive(addEffect, caster, caster);
        }
        else
        {
            EffectActive(effect, caster, caster);
        }

        if (!isPossibleToMinus)
        {
            if (Number < 0)
            {
                Number = 0;
            }
        }
        return Number;
    }
}
