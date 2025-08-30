using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "GetBuffStack", menuName = "Buffs/GetBuffStack")]
public class GetBuffStack : BuffActive
{

    public override void Activate(ref int stack, Structure caster, int input, Buff buff)
    {
        stack += input;
    }
}
