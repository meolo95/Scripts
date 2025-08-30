using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "Rupture", menuName = "BuffSO/Rupture")]
public class Rupture : Buffs
{
    public override Buff buff
    {
        get { return Buff.Rupture; }
    }
    protected override int ActNum(int input)
    {
        if (Number == 0)
        {
            return input;
        }
        output = (int)(Utils.GetEpsilonValue(input * 1.5f));
        return output;
    }
}
