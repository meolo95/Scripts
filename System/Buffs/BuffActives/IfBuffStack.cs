using Demo_Project;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfBuffStack", menuName = "Buffs/If/IfBuffStack")]
public class IfBuffStack : BuffActive
{
    public EqualSign sign;
    public override bool If(ref int stack, Structure caster, int input)
    {
        if (sign == EqualSign.more)
        {
            return stack >= input;
        }
        else if (sign == EqualSign.less)
        {
            return stack <= input;
        }
        else // EqualSign.equal
        {
            return stack == input;
        }
    }


}
