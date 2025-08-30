using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GiveBuff", menuName = "AbActive/GiveBuff")]
public class GiveBuff : AbActive
{
    public bool isMinus;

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

    public Buff buff;
    public override void Activate(int num, LineCell target, Structure caster)
    {
        EffectActive(target.GetStructure(), caster);
        BuffApply(target, num, buff);
    }
}
