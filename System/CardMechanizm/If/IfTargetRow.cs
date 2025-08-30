using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfTargetRow", menuName = "AbActive/If/IfTargetRow")]
public class IfTargetRow : AbActive
{
    public bool Equal;

    public override bool If(int num, Structure target, Structure caster)
    {
        if (target == null)
        {
            return false;
        }
        if (target.state == State.Die)
        {
            Debug.Log("IfTargetRow:targetDie");
            return false;
        }

        if (Equal)
        {
            if (target.cell.row == caster.cell.row)
            {
                return true;
            }
            return false;
        }
        else
        {
            if (target.cell.row != caster.cell.row)
            {
                return true;
            }
            return false;
        }
    }
}
