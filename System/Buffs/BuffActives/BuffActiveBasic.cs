using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffActiveBasic", menuName = "Buffs/BuffActiveBasic")]
public class BuffActiveBasic : BuffActive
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
}
