using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MovingType : ScriptableObject
{


    public virtual bool CheckToMove(Structure caster)
    {
        return false;
    }

    public virtual LineCell CheckToCell(Structure caster)
    {
        return null;
    }

    public void MoveToCell(Structure caster, LineCell cell)
    {
        if (cell != null)
        {
            if (!cell.IsActive())
            {
                caster.cell.row.MoveCellToCell(caster.cell, cell);
            }
        }
        else
        {
            Debug.Log("NullCellNoMove");
        }
    }

    public virtual LineCell MoveDecision(Structure caster)
    {
        return null;
    }
}
