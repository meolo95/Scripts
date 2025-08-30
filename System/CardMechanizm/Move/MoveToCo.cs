using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "MoveToCo", menuName = "AbActive/MoveToCo")]
public class MoveToCo : AbActive
{
    public override void Activate(int num, Structure caster)
    {
        for (int i = 0; i < num; i++)
        {
            LineCell cell = caster.cell;
            if (cell.row.cellbyXY(cell, activeTargets.xy[0].Key, activeTargets.xy[0].Value) != null && 
                !cell.row.cellbyXY(cell, activeTargets.xy[0].Key, activeTargets.xy[0].Value).IsActive())
            {
                cell.row.MoveCellToCell(cell, cell.row.cellbyXY(cell, activeTargets.xy[0].Key, activeTargets.xy[0].Value));
            }
        }
    }

    public override List<LineCell> Targets(LineCell target, ActiveTargets actT, Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        LineCell cell = caster.cell;
        if (cell.row.cellbyXY(cell, activeTargets.xy[0].Key, activeTargets.xy[0].Value) != null)
        {
            temp.Add(cell.row.cellbyXY(cell, activeTargets.xy[0].Key, activeTargets.xy[0].Value));
        }
        
        return temp;
    }
}

