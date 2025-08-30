using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "IfInRangeMovable", menuName = "LimitSO/IfInRangeMovable")]
public class IfInRangeMovable : IfInRange
{

    public override List<LineCell> Targets(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        temp = caster.cell.row.CellByXY(caster.cell, range.xy);
        
        List<LineCell> newTemp = new List<LineCell>();
        foreach (var cell in temp)
        {

            if (cell.IsMovablePredict(caster.cell))
            {
                newTemp.Add(cell);
            }
        }
        return newTemp;
    }
}
