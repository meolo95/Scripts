using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "MarksmanMove", menuName = "MovingType/MarksmanMove")]
public class MarksmanMove : MovingType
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
                return MoveDecision(caster);
            }
        }
        return null;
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
            if (cell.cellIndex.Item1 == 2 || cell.cellIndex.Item1 == 3)
            {
                temp.Add(cell);
            }
        }
        
        List<LineCell> FrontEmptyCells = new List<LineCell>();

        foreach (var cell in temp)
        {
            if(!cell.row.OpposeRow.FrontCheck(cell))
            {
                FrontEmptyCells.Add(cell);
            }
        }
        int shortestPathLength = int.MaxValue;
        LineCell bestCell = null;
        List<LineCell> path = new List<LineCell> ();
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

            if (path[0] == null)
            {
                Debug.Log("path0Null");
            }
            return path[0];

        }
        else
        {
            return IfFailed(caster);
        }

    }

    public LineCell IfFailed(Structure caster)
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
            Debug.Log("Try-1");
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
            Debug.Log("Try1");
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

        Debug.Log("NowhereToGo");
        return null;
    }

    public bool Fail(Structure caster)
    {
        int direction = 0;
        List<LineCell> temp = new List<LineCell>();


        int Upcount = 0;
        int IsUpBlock = 0;
        int CheckUntilEmpty(LineCell Cell, int row, int column)
        {
            if (IsUpBlock != 3)
            {
                IsUpBlock -= 1;
            }
            else
            {
                return 101;
            }
            LineCell temp = Cell.row.cellbyXY(Cell, row, column);
            if (temp == null)
            {
                Upcount = 101;
                return Upcount;
            }
            Upcount++;
            if (temp.cellIndex.Item1 == 2)
            {
                if (caster.cell.row.OpposeRow.FrontCheck(temp))
                {
                    return CheckUntilEmpty(temp, 1, 0);
                }
                else
                {
                    if (temp.IsActive())
                    {
                        IsUpBlock += 2;
                        return CheckUntilEmpty(temp, 1, 0);
                    }
                    return Upcount;
                }
            }
            else if (temp.cellIndex.Item1 == 3)
            {
                if (caster.cell.row.OpposeRow.FrontCheck(temp))
                {
                    return CheckUntilEmpty(temp, -1, 0);
                }
                else
                {
                    if (temp.IsActive())
                    {
                        IsUpBlock += 2;
                        return CheckUntilEmpty(temp, -1, 0);
                    }
                    return Upcount;
                }
            }
            else
            {
                return CheckUntilEmpty(temp, 1, 0);
            }
        }

        int Downcount = 0;
        int IsDownBlock = 0;
        int CheckUntilDownEmpty(LineCell Cell, int row, int column)
        {
            if (IsDownBlock != 3)
            {
                IsDownBlock -= 1;
            }
            else
            {
                return 101;
            }
            LineCell temp = Cell.row.cellbyXY(Cell, row, column);
            if (temp == null)
            {
                Downcount = 101;
                return Downcount;
            }
            Downcount++;
            if (temp.cellIndex.Item1 == 2)
            {
                if (caster.cell.row.OpposeRow.FrontCheck(temp))
                {
                    return CheckUntilDownEmpty(temp, 1, 1);
                }
                else
                {
                    if (temp.IsActive())
                    {
                        IsDownBlock += 2;
                        return CheckUntilEmpty(temp, 1, 1);
                    }
                    return Downcount;
                }
            }
            else if (temp.cellIndex.Item1 == 3)
            {
                if (caster.cell.row.OpposeRow.FrontCheck(temp))
                {
                    return CheckUntilDownEmpty(temp, -1, 1);
                }
                else
                {
                    if (temp.IsActive())
                    {
                        IsDownBlock += 2;
                        return CheckUntilEmpty(temp, -1, 1);
                    }
                    return Downcount;
                }
            }
            else
            {
                return CheckUntilDownEmpty(temp, 1, 1);
            }
        }

        int up = CheckUntilEmpty(caster.cell, 0, 0);
        int down = CheckUntilDownEmpty(caster.cell, 0, 0);

        if (up > down)
        {
            direction = 1;
        }
        else if (up == down)
        {
            if (Utils.Random(50))
            {
                direction = -1;
            }
            else
            {
                direction = 1;
            }
        }
        else
        {
            direction = -1;
        }

        if (up > 100 && down > 100)
        {
            direction = 0;
        }
        else if (up > 100)
        {
            direction = 1;
        }
        else if (down > 100)
        {
            direction = -1;
        }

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

        if (direction == -1)
        {
            if (caster.cell.cellIndex.Item1 == 3)
            {
                if (!TryMoveCell(-1, 0))
                {
                    TryMoveCell(0, -1);
                }
            }
            else
            {
                if (!TryMoveCell(1, 0))
                {
                    TryMoveCell(0, -1);
                }
            }
        }
        else if (direction == 1)
        {

            if (caster.cell.cellIndex.Item1 == 3)
            {
                if (!TryMoveCell(-1, 1))
                {
                    TryMoveCell(0, 1);
                }
            }
            else
            {
                if (!TryMoveCell(1, 1))
                {
                    TryMoveCell(0, 1);
                }
            }
        }

        if (direction == 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
