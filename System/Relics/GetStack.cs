using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu (fileName = "GetStack", menuName = "Relics/GetStack")]
public class GetStack : RActive
{
    public bool isLess;

    public override void Activate(ref int stack, Structure caster, int stackLimit, int input, Sprite sprite)
    {
        if (!isLess)
        {
            if (stack >= stackLimit)
            {
                stack += input;
            }
        }
        else
        {
            if (stack < stackLimit)
            {
                stack += input;
            }
        }
    }
}
