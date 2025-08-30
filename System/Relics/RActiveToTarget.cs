using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "RActiveToTarget", menuName = "Relics/RActiveToTarget")]
public class RActiveToTarget : RActive
{
    public bool IsInput;
    public bool stacking;
    public override void Activate(ref int stack, Structure caster, int stackLimit, int input, Structure target, CardStructure card, Sprite sprite)
    {
        if (IsInput)
        {
            if (stack >= stackLimit)
            {
                HighlightRelic(caster, sprite);
                active.Activate(input);
                active.Activate(input, caster);
                active.Activate(input, target.cell, caster);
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
                active.Activate(stack);
                active.Activate(stack, caster);
                active.Activate(stack, target.cell, caster);
                if (!stacking)
                {
                    stack = 0;
                }
            }
        }
    }
    public override void Activate(ref int stack, Structure caster, int stackLimit, int input, Structure target, Sprite sprite)
    {
        if (IsInput)
        {
            if (stack >= stackLimit)
            {
                HighlightRelic(caster, sprite);
                active.Activate(input);
                active.Activate(input, caster);

                if (target.cell != null)
                {
                    Debug.Log($"cellIndex : {target.cell.cellIndex.Item1}, {target.cell.cellIndex.Item2}");
                }

                active.Activate(input, target.cell, caster);
                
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
                active.Activate(stack);
                active.Activate(stack, caster);
                active.Activate(stack, target.cell, caster);
                if (!stacking)
                {
                    stack = 0;
                }
            }
        }
    }
}