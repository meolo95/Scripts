using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Melees : AbActive
{
    public bool IsMeleeTarget;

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
                    temp.Add(cell);
                    return temp;
                }
            }
            return temp;
        }

        foreach (var cell in caster.cell.row.OpposeRow.FrontCells(caster.cell, 4))
        {
            //temp.Add(cell);
            if (cell.isActive)
            {
                temp.Add(cell);
                return temp;
            }
        }
        return temp;
    }
}
