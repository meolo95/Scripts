using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Fatigue", menuName = "BuffSO/Fatigue")]
public class Fatigue : Buffs
{
    public override Buff buff
    {
        get { return Buff.Fatigue; }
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
