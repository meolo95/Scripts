using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Weak", menuName = "BuffSO/Weak")]
public class Weak : Buffs
{
    public override Buff buff
    {
        get { return Buff.Weak; }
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