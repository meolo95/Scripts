using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu (fileName = "SetStack", menuName = "Relics/SetStack")]
public class SetStack : RActive
{
    
    public override void Activate(ref int stack, Structure caster, int stackLimit, int input, Sprite sprite)
    {
        if (stack >= stackLimit)
        {
            stack = input;
        }
    }
}
