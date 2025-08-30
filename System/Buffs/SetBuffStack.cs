using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SetBuffStack", menuName = "Buffs/SetBuffStack")]
public class SetBuffStack : BuffActive
{
    public override void Activate(ref int stack, Structure caster, int input, Buff buff)
    {
        stack = input;
    }
}
