using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "AssasinMove", menuName = "MovingType/AssasinMove")]
public class AssasinMove : MovingType
{
    AStarPathfinding AStar = new AStarPathfinding();

    public override LineCell CheckToCell(Structure caster)
    {
        return MoveDecision(caster);
    }



    public override LineCell MoveDecision(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        Dictionary<LineCell, int> LineCellByProtectionValue = new Dictionary<LineCell, int>();
        LineCell target = null;

        for (int i = 2; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (j == 3 && i == 2)
                {
                    continue;
                }

                int tempSum = 9999;
                foreach (var cell in caster.cell.row.OpposeRow.FrontCells(i, j))
                {
                    if (cell.IsActive())
                    {
                        if (tempSum == 9999)
                        {
                            tempSum = 0;
                        }
                        tempSum += cell.GetStructure().ProtectionValue;
                    }
                }
                target = caster.cell.row.AllLine[i][j];
                LineCellByProtectionValue.Add(target, tempSum);
            }
        }

        var sortedLineCells = LineCellByProtectionValue.OrderBy(pair => pair.Value)
                                      .ToList();


        List<LineCell> Path = new List<LineCell>();
        int[] row = new int[] { 2, 3 };
        if (caster.cell.cellIndex.Item1 == 1)
        {
            row = new int[] { 1, 2, 3 };
        }
        if (caster.cell.cellIndex.Item1 == 0)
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
                //Debug.Log("CantGo");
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
