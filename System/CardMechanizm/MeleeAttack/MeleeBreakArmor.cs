using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[CreateAssetMenu (fileName = "MeleeBreakArmor", menuName = "AbActive/Melee/MeleeBreakArmor")]
public class MeleeBreakArmor : Melees
{


    public int length;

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
                    //EffectActive(cell.GetStructure(), caster);
                    cell.GetStructure().DownShield(num);
                    break;
                }
            }
        }

    }
    
}
