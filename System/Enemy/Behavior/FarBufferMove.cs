using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FarBufferMove", menuName = "MovingType/FarBufferMove")]
public class FarBufferMove : MovingType
{

    public override LineCell CheckToCell(Structure caster)
    {
        return MoveDecision(caster);
    }

    public bool IsFront(Structure caster)
    {
        foreach (var cell in caster.cell.row.FrontCells(caster.cell, caster.cell.cellIndex.Item1))
        {
            if (cell.IsActive())
            {
                return false;
            }
        }
        return MoveDecision(caster);
    }

    public void IsBackAllies(Structure caster)
    {
        if (caster.cell.row.BackCells(caster.cell, caster.cell.cellIndex.Item1 + 1) == null)
        {

        }
    }

    public override LineCell MoveDecision(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        LineCell target = null;

        foreach (var cell in caster.cell.row.AllCells)
        {
            if (cell.IsActive())
            {
                if (cell.GetStructure().ProtectionValue > caster.ProtectionValue)
                {
                    temp.Add(cell);
                }
            }
        }

        if (temp.Count > 0)
        {
            target = temp[0];
            foreach (var cell in temp)
            {
                if (cell.GetStructure().ProtectionValue > target.GetStructure().ProtectionValue)
                {
                    target = cell;
                }
            }
        }

        int direction = 0;

        if (target != null)
        {
            if (caster.cell.cellIndex.Item2 > target.cellIndex.Item2)
            {
                direction = -1;
            }
            else
            {
                direction = 1;
            }

            if (caster.cell.row.FrontCells(caster.cell, caster.cell.cellIndex.Item1).Contains(target))
            {
                direction = 0;
            }
        }


        LineCell tempcell = caster.cell;
        LineCell nextCell;

        bool TryMoveCell(int xOffset, int yOffset)
        {
            nextCell = tempcell.row.cellbyXY(tempcell, xOffset, yOffset);
            if (nextCell != null && nextCell.IsMovablePredict(caster.cell))
            {
                return true;
            }
            return false;
        }

        if (direction == -1)
        {
            if (TryMoveCell(1, 0))
            {
                return nextCell;
            }
            if (TryMoveCell(0, -1))
            {
                return nextCell;
            }

            if (caster.cell.cellIndex.Item1 == 3)
            {
                if (TryMoveCell(-1, 0))
                {
                    return nextCell;
                }
            }
        }
        else if (direction == 1)
        {
            if (TryMoveCell(1, 1))
            {
                return nextCell;
            }

            if (TryMoveCell(0, 1))
            {
                return nextCell;
            }


            if (caster.cell.cellIndex.Item1 == 3)
            {
                if (TryMoveCell(-1, 1))
                {
                    return nextCell;
                }
            }
        }

        return null;
    }
}
