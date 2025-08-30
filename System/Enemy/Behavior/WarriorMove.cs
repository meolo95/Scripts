using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WarriorMove", menuName = "MovingType/WarriorMove")]
public class WarriorMove : MovingType
{
    AStarPathfinding AStar = new AStarPathfinding();
    public override LineCell CheckToCell(Structure caster)
    {
        return IsFront(caster);
    }

    public LineCell IsFront(Structure caster)
    {
        foreach (var cell in caster.cell.row.OpposeRow.FrontCells(caster.cell, 4))
        {
            if (cell.IsActive())
            {
                return null;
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
        int direction = 0;
        List<LineCell> temp = new List<LineCell>();

        foreach (var cell in caster.cell.row.AllCells)
        {
            if (cell.cellIndex.Item1 == 0 || cell.cellIndex.Item1 == 1)
            {
                temp.Add(cell);
            }
        }

        List<LineCell> FrontEmptyCells = new List<LineCell>();

        foreach (var cell in temp)
        {
            if (cell.row.OpposeRow.FrontCheck(cell))
            {
                FrontEmptyCells.Add(cell);
            }
        }
        int shortestPathLength = int.MaxValue;
        LineCell bestCell = null;
        List<LineCell> path = new List<LineCell>();
        foreach (var cell in FrontEmptyCells)
        {
            path = AStar.FindPath(caster.cell, cell);

            if (path.Count > 0) // Valid path found
            {
                int pathLength = path.Count; // Length of the path

                if (pathLength < shortestPathLength)
                {
                    shortestPathLength = pathLength;
                    bestCell = cell;
                }
            }
        }

        if (bestCell != null)
        {
            path = AStar.FindPath(caster.cell, bestCell);

            //caster.cell.row.MoveCellToCell(caster.cell, path[0]);
            return path[0];
        }
        else
        {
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

            if (Utils.Random(50))
            {
                if (TryMoveCell(-1, 0))
                {
                    return nextCell;

                }
                if (TryMoveCell(-1, 1))
                {
                    return nextCell;
                }
            }
            else
            {
                if (TryMoveCell(-1, 1))
                {
                    return nextCell;
                }
                if (TryMoveCell(-1, 0))
                {
                    return nextCell;
                }
            }

            return null;
        }
    }

    
}
