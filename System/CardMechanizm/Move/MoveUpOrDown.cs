using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "MoveUpOrDown", menuName = "AbActive/MoveUpOrDown")]
public class MoveUpOrDown : AbActive
{

    public override void Activate(int num, Structure caster)
    {
        LineCell tempcell = caster.cell;
        LineCell nextCell;

        bool TryMoveCell(int xOffset, int yOffset)
        {
            nextCell = tempcell.row.cellbyXY(tempcell, xOffset, yOffset);
            if (nextCell != null && nextCell.IsMovable())
            {
                tempcell.row.MoveCellToCell(tempcell, nextCell);
                return true;
            }
            return false;
        }

        if (Utils.Random(0.5f))
        {
            if (!TryMoveCell(0, -1))
            {
                TryMoveCell(0, 1);
            }
        }
        else
        {
            if (!TryMoveCell(0, 1))
            {
                TryMoveCell(0, -1);
            }
        }


    }

}