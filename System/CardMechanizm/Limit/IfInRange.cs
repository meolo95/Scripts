using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfInRange", menuName = "LimitSO/IfInRange")]
[System.Serializable]
public class IfInRange : CardLimit
{
    public ActiveTargets range;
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

    public virtual List<LineCell> Targets(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        if (caster.state == State.Die)
        {
            return temp;
        }
        temp = caster.cell.row.CellByXY(caster.cell, range.xy);
        return temp;
    }
}
