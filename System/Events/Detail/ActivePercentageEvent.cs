using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[CreateAssetMenu (fileName = "ActivePercentageEvent", menuName = "Events/ActivePercentageEvent")]
public class ActivePercentageEvent : BasicEvent
{
    
    public override bool Activate(int input)
    {
        if (Utils.Random(input))
        {
            return true;
        }
        return false;
    }
    public override bool Activate(int input, Structure caster)
    {
        if (Utils.Random(input))
        {
            return true;
        }
        return false;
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
