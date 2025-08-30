using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[CreateAssetMenu (fileName = "ActiveEvent", menuName = "Events/ActiveEvent")]
public class ActiveEvent : BasicEvent
{
    public bool isMinus;
    public override bool Activate(int input)
    {
        if (isMinus)
        {
            input = -input;
        }
        active.Activate(input);
        return true;
    }
    public override bool Activate(int input, Structure caster)
    {
        if (isMinus)
        {
            input = -input;
        }
        active.Activate(input, caster);
        return true;
    }

    public override bool If()
    {
        return active.If();
    }
    public override bool If(int input)
    {
        if (isMinus)
        {
            input = -input;
        }
        return active.If(input);
    }
    public override bool If(int input, Structure caster)
    {
        if (isMinus)
        {
            input = -input;
        }
        return base.If(input, caster);
    }
}
