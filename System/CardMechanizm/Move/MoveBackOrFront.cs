using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "MoveBackOrFront", menuName = "AbActive/MoveBackOrFront")]
public class MoveBackOrFront : AbActive
{
    public bool isFront;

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

        if (isFront)
        {
            if (Utils.Random(0.5f))
            {
                if (!TryMoveCell(-1, 0))
                {
                    TryMoveCell(-1, -1);
                }
            }
            else
            {
                if (!TryMoveCell(-1, -1))
                {
                    TryMoveCell(-1, 0);
                }
            }
        }
        else
        {
            if (Utils.Random(0.5f))
            {
                if (!TryMoveCell(1, 0))
                {
                    TryMoveCell(1, 1);
                }
            }
            else
            {
                if (!TryMoveCell(1, 1))
                {
                    TryMoveCell(1, 0);
                }
            }
        }



    }

}
