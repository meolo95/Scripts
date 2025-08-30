using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "RActiveRepeat", menuName = "Relics/RActiveRepeat")]
public class RActiveRepeat : RActive
{
    public bool IsInput;
    public bool stacking;
    public override void Activate(ref int stack, Structure caster, int stackLimit, int input, Sprite sprite)
    {


        if (IsInput)
        {
            if (stack >= stackLimit)
            {
                HighlightRelic(caster, sprite);
                for (int i = 0; i < stack; i++)
                {
                    active.Activate(input);
                    active.Activate(input, caster);
                }
                if (!stacking)
                {
                    stack = 0;
                }
            }
        }
        else
        {
            if (stack >= stackLimit)
            {
                HighlightRelic(caster, sprite);
                for (int i = 0; i < stack; i++)
                {
                    active.Activate(stack);
                    active.Activate(stack, caster);
                }
                if (!stacking)
                {
                    stack = 0;
                }
            }
        }
    }
    
}