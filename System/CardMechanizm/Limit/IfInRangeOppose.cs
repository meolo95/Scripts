using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfInRangeOppose", menuName = "LimitSO/IfInRangeOppose")]
public class IfInRangeOppose : IfInRange
{

    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (target != null)
        {
            if (Targets(caster).Contains(target))
            {
                return true;
            }
            return false;
        }
        return false;
    }

    public override List<LineCell> Targets(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        foreach (var cell in caster.cell.row.OpposeRow.FrontCells(caster.cell, 4))
        {
            temp.Add(cell);
            if (cell.isActive)
            {
                //temp.Add(cell);
                //return temp;
            }
        }
        return temp;
    }
}
