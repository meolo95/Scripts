using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Shock", menuName = "BuffSO/Shock")]
public class Shock : Buffs
{

    public override Buff buff
    {
        get { return Buff.Shock; }
    }
    protected override int ActNum(int input)
    {
        if (Number == 0)
        {
            return input;
        }
        output = (int)(Utils.GetEpsilonValue(input * 0.75f));
        return output;
    }

}