using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfInRangeByCaster", menuName = "LimitSO/IfInRangeByCaster")]
public class IfInRangeByCaster : CardLimit
{
    public ActiveTargets range;
    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (target != null)
        {
            if (caster.cell.row.CellByXY(caster.cell, range.xy).Contains(target))
            {
                return true;
            }
            return false;
        }
        return false;
    }
}
