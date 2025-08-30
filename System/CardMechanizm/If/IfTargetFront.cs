using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfTargetCasterFront", menuName = "AbActive/If/IfTargetCasterFront")]
public class IfTargetFront : AbActive
{
    public override bool If(int num, Structure target, Structure caster)
    {
        if (target == null)
        {
            return false;
        }

        if (Targets(caster).Contains(target.cell))
        {
            Debug.Log("Yeah");
            return true;
        }
        return false;
    }

    public override bool Predict(int num, Structure caster)
    {
        return If(num, caster);
    }

    public override List<LineCell> Targets(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        foreach (var cell in caster.cell.row.OpposeRow.FrontCells(caster.cell, 4))
        {
            //temp.Add(cell);
            temp.Add(cell);
        }
        return temp;
    }

}
