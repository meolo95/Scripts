using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "MoveToCoTarget", menuName = "AbActive/MoveToCoTarget")]
public class MoveToCoTarget : AbActive
{

    public override void Activate(int num, LineCell target, Structure caster)
    {
        List<LineCell> targets = Targets(target, activeTargets, caster);
        
        if (targets.Count <= 0)
        {
            return;
        }

        for (int i = 0; i < num; i++)
        {
            LineCell rCell = targets[Utils.GetRandomIndex(0, targets.Count)];

            target.row.MoveCellToCell(target, rCell);
        }
    }

    public override List<LineCell> Targets(LineCell target, ActiveTargets actT, Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        LineCell cell = target;

        foreach (var act in actT.xy)
        {
            if (cell.row.cellbyXY(cell, act.Key, act.Value) != null)
            {
                temp.Add(cell.row.cellbyXY(cell, act.Key, act.Value));
            }
        }
        
        return temp;
    }
}

