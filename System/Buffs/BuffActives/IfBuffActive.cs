using Demo_Project;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfBuffActive", menuName = "Buffs/If/IfBuffActive")]
public class IfBuffActive : BuffActive
{
    public bool IsInput;
    public override bool If(ref int stack, Structure caster, int input, Structure target, CardStructure card)
    {
        if (IsInput)
        {
            return active.If(input) && active.If(input, caster) && active.If(target.cell);
        }
        else
        {
            return active.If(stack) && active.If(stack, caster) && active.If(target.cell);
        }
    }

    public override bool If(ref int stack, Structure caster, int input, Structure target)
    {
        if (IsInput)
        {
            return active.If(input) && active.If(input, caster) && active.If(target.cell) && active.If(input, target, caster);
        }
        else
        {
            return active.If(stack) && active.If(stack, caster) && active.If(target.cell) && active.If(stack, target, caster);
        }
    }

    public override bool If(ref int stack, Structure caster, int input)
    {
        if (IsInput)
        {
            return active.If(input) && active.If(input, caster);
        }
        else
        {
            return active.If(stack) && active.If(stack, caster);
        }
    }
    public override bool If(ref int stack, Structure caster, int input, Property property)
    {
        if (IsInput)
        {
            return active.If(input) && active.If(input, caster) && active.If(input, property);
        }
        else
        {
            return active.If(stack) && active.If(stack, caster) && active.If(input,property);
        }
    }
    public override bool If(ref int stack, Structure caster, int input, LineCell before, LineCell after)
    {
        if (IsInput)
        {
            return active.If(input) && active.If(input, caster) && active.If(before, after);
        }
        else
        {
            return active.If(stack) && active.If(stack, caster) && active.If(before, after);
        }
    }



}
