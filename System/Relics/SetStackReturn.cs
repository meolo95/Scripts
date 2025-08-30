using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu (fileName = "SetStackReturn", menuName = "Relics/SetStackReturn")]
public class SetStackReturn : RActive
{
    
    public override void Activate(ref int stack, Structure caster, int stackLimit, int input, Sprite sprite)
    {
        if (stack >= stackLimit)
        {
            stack = active.ReturnNumber(input);
        }
    }
}
