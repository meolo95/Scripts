using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffActiveToTarget", menuName = "Buffs/BuffActiveToTarget")]
public class BuffActiveToTarget : BuffActive
{
    public bool IsInput;
    public bool stacking = true;
    public bool IsRepeat;
    public override void Activate(ref int stack, Structure caster, int input, Buff buff)
    {
        if (IsInput)
        {
            HighlightBuff(caster, buff);
            if (IsRepeat)
            {
                for (int i = 0; i < stack; i++)
                {
                    active.Activate(input);
                    active.Activate(input, caster);
                }
            }
            else
            {
                active.Activate(input);
                active.Activate(input, caster);
            }
            if (!stacking)
            {
                stack = 0;
            }
        }
        else
        {
            HighlightBuff(caster, buff);
            active.Activate(stack);
            active.Activate(stack, caster);
            if (!stacking)
            {
                stack = 0;
            }
        }

        
    }

    public override void Activate(ref int stack, Structure caster, int input, Structure target, CardStructure card, Buff buff)
    {
        if (IsInput)
        {
            HighlightBuff(caster, buff);

            if (IsRepeat)
            {
                for (int i = 0; i < stack; i++)
                {
                    active.Activate(input);
                    active.Activate(input, caster);
                    

                    if (target.state == State.Live)
                    {
                        if (target.cell.IsActive())
                        {
                            active.Activate(input, target.cell, caster);
                        }
                    }
                }
            }
            else
            {
                active.Activate(input);
                active.Activate(input, caster);
                if (target.state == State.Live)
                {
                    if (target.cell.IsActive())
                    {
                        active.Activate(input, target.cell, caster);
                    }
                }
            }
            if (!stacking)
            {
                stack = 0;
            }
        }
        else
        {
            HighlightBuff(caster, buff);
            active.Activate(stack);
            active.Activate(stack, caster);
            if (target.state == State.Live)
            {
                if (target.cell.IsActive())
                {
                    active.Activate(stack, target.cell, caster);
                }
            }
            if (!stacking)
            {
                stack = 0;
            }
        }
    }
    public override void Activate(ref int stack, Structure caster, int input, Structure target, Buff buff)
    {
        if (IsInput)
        {
            HighlightBuff(caster, buff);


            if (IsRepeat)
            {
                for (int i = 0; i < stack; i++)
                {
                    active.Activate(input);
                    active.Activate(input, caster);

                    if (target != null)
                    {
                        if (target.state == State.Live)
                        {
                            if (target.cell.IsActive())
                            {
                                active.Activate(input, target.cell, caster);
                            }
                        }
                    }
                }

                if (!stacking)
                {
                    stack = 0;
                }
            }
            else
            {
                active.Activate(input);
                active.Activate(input, caster);

                if (target != null)
                {
                    if (target.state == State.Live)
                    {
                        if (target.cell.IsActive())
                        {
                            active.Activate(input, target.cell, caster);
                        }
                    }
                }
                if (!stacking)
                {
                    stack = 0;
                }
            }
        }
        else
        {
            HighlightBuff(caster, buff);
            active.Activate(stack);
            active.Activate(stack, caster);
            if (target != null)
            {
                if (target.state == State.Live)
                {
                    if (target.cell.IsActive())
                    {
                        active.Activate(stack, target.cell, caster);
                    }
                }
            }
            
            if (!stacking)
            {
                stack = 0;
            }
        }
    }
}
