using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[CreateAssetMenu (fileName = "ActiveIf", menuName = "Events/ActiveIf")]
public class ActiveIf : BasicEvent
{
    

    public override bool Activate(int input)
    {
        return active.If(input);
    }
    public override bool Activate(int input, Structure caster)
    {
        return active.If(input, caster);
    }

    public override bool If()
    {
        return true;
    }
    public override bool If(int input)
    {
        return true;
    }
}
