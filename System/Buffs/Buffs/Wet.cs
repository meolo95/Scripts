using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Wet", menuName = "BuffSO/Wet")]
public class Wet : Buffs
{

    public override Buff buff
    {
        get { return Buff.Wet; }
    }
    protected override int ActNum(int input)
    {
        if (Number == 0)
        {
            return input;
        }
        float temp = 1 + 0.01f * Number;

        if (RelicsManager.Instance.IsEquiped(147))
        {
            if (caster.structureType == StructureType.Enemy)
            {
                temp = 1 + 0.02f * Number;
            }
        }

        output = (int)(Utils.GetEpsilonValue(input * temp));
        return output;
    }

}