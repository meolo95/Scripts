using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "BruiserMove", menuName = "MovingType/BruiserMove")]
public class BruiserMove : MovingType
{
    AStarPathfinding AStar = new AStarPathfinding();
    public override LineCell CheckToCell(Structure caster)
    {
        return MoveDecision(caster);
    }

    public bool IsFront(Structure caster)
    {
        if(caster.cell.cellIndex.Item1 > 1)
        {
            return IfBackMoveDecsion(caster);
        }
        else
        {
            return MoveDecision(caster);
        }
    }

    public void IsBackAllies(Structure caster)
    {
        if (caster.cell.row.BackCells(caster.cell, caster.cell.cellIndex.Item1 + 1) == null)
        {

        }
    }

    public bool IfBackMoveDecsion(Structure caster)
    {
        LineCell tempcell = caster.cell;
        LineCell nextCell;

        bool TryMoveCell(int xOffset, int yOffset)
        {
            nextCell = tempcell.row.cellbyXY(tempcell, xOffset, yOffset);
            if (nextCell != null && nextCell.IsMovablePredict(caster.cell))
            {
                tempcell.row.MoveCellToCell(tempcell, nextCell);
                return true;
            }
            return false;
        }

        if (Utils.Random(50))
        {
            if (!TryMoveCell(-1, 0))
            {
                if (!TryMoveCell(-1, 1))
                {
                }
            }
        }
        else
        {
            if (!TryMoveCell(-1, 1))
            {
                if (!TryMoveCell(-1, 0))
                {
                }
            }
        }
        

        return true;
    }


    public override LineCell MoveDecision(Structure caster)
    {
        int direction = 0;
        List<LineCell> temp = new List<LineCell>();
        Dictionary<LineCell, int> LineCellByHealth = new Dictionary<LineCell, int>();
        LineCell target = null;

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (j == 3 && i == 0)
                {
                    continue;
                }

                int tempSum = 0;
                foreach (var cell in caster.cell.row.OpposeRow.FrontCells(i, j))
                {
                    if (cell.IsActive())
                    {
                        tempSum += cell.GetStructure().Hp;
                    }
                }
                target = caster.cell.row.AllLine[i][j];
                LineCellByHealth.Add(target, tempSum);
            }
        }

        var sortedLineCells = LineCellByHealth.OrderByDescending(pair => pair.Value)
                                      .ToList();


        List<LineCell> Path = new List<LineCell>();
        int[] row = new int[] { 0, 1, 2 };
        if (caster.cell.cellIndex.Item1 == 3)
        {
            row = new int[] { 0, 1, 2, 3 };
        }
        LineCell tempcell = caster.cell;
        LineCell nextCell = null;
        foreach (var cell in sortedLineCells)
        {
            Path = AStar.FindPath(caster.cell, cell.Key, row);
            //nextCell = cell.Key;

            if (Path.Count != 0)
            {
                nextCell = Path[0];
                if (nextCell != null && nextCell.IsMovablePredict(caster.cell))
                {
                    return nextCell;
                }
                else
                {
                    Debug.Log("Blocked");
                    continue;
                }
            }
            else
            {
                Debug.Log("CantGo");
                continue;
            }
        }

        bool TryMoveCell(int xOffset, int yOffset)
        {
            nextCell = tempcell.row.cellbyXY(tempcell, xOffset, yOffset);
            if (nextCell != null && nextCell.IsMovablePredict(caster.cell))
            {
                return true;
            }
            return false;
        }

        if (Utils.Random(50))
        {
            if (TryMoveCell(1, 0))
            {
                return nextCell;

            }
            if (TryMoveCell(1, 1))
            {
                return nextCell;
            }
        }
        else
        {
            if (TryMoveCell(1, 1))
            {
                return nextCell;
            }
            if (TryMoveCell(1, 0))
            {
                return nextCell;
            }
        }

        return null;
    }
}
