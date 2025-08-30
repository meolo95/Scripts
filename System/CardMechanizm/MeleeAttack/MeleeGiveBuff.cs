using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[CreateAssetMenu (fileName = "MeleeGiveBuff", menuName = "AbActive/Melee/MeleeGiveBuff")]
public class MeleeGiveBuff : Melees
{
    public int length;
    public Buff buff;

    bool isMinus;

    public override int InterNumber(int input)
    {
        return input;
    }

    public override int ReturnNumber(int input)
    {
        if (isMinus)
        {
            return InterNumber(input) * -1;
        }
        else
        {
            return InterNumber(input);
        }
    }


    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

        if (cells != null)
        {
            foreach (LineCell cell in cells)
            {
                if (cell.IsActive())
                {
                    EffectActive(cell.GetStructure(), caster);
                    cell.GetStructure().GiveBuff(ReturnNumber(num), buff);
                    break;
                }
            }
        }

    }

}
