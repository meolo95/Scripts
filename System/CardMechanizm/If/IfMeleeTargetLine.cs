using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfMeleeTargetLine", menuName = "AbActive/If/IfMeleeTargetLine")]
public class IfMeleeTargetLine : AbActive
{

    public Line line;
    public override bool If(int num, Structure caster)
    {
        if (Targets(caster).Count != 0)
        {
            if (Targets(caster)[0].GetStructure().line == line)
            {
                return true;
            }
            return false;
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
            if (cell.isActive)
            {
                temp.Add(cell);
                return temp;
            }
        }
        return temp;
    }

}
