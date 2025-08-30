using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[CreateAssetMenu (fileName = "MeleeGiveBuffCells", menuName = "AbActive/Melee/MeleeGiveBuffCells")]
public class MeleeGiveBuffCells : MeleeGiveBuff
{



    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

        if (cells != null)
        {
            foreach (LineCell cell in cells)
            {
                if (cell.IsActive())
                {
                    cell.GetStructure().GiveBuff(ReturnNumber(num), buff);
                    break;
                }
            }
        }

    }


    public override List<LineCell> Targets(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();

        if (caster.IsEquipped(163) || caster.BuffManager.BuffNumber(Buff.Assassination) > 0)
        {
            foreach (var cell in caster.cell.row.OpposeRow.BackCells(caster.cell, 0))
            {
                //temp.Add(cell);
                if (cell.isActive)
                {
                    temp = cell.row.CellByXY(cell, activeTargets.xy);
                    return temp;
                }
            }
            return temp;
        }

        foreach (var cell in caster.cell.row.OpposeRow.FrontCells(caster.cell, 4))
        {
            if (cell.isActive)
            {
                temp = cell.row.CellByXY(cell, activeTargets.xy);
                return temp;
            }
        }

        return temp;
    }
}
