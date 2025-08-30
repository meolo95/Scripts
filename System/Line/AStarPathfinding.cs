using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AStarPathfinding
{
    public LineCell startCell;
    public LineCell goalCell;

    private List<LineCell> OpenList = new List<LineCell>();
    private HashSet<LineCell> ClosedList = new HashSet<LineCell>();

    private Dictionary<LineCell, LineCell> cameFrom = new Dictionary<LineCell, LineCell>();
    private Dictionary<LineCell, float> gCost = new Dictionary<LineCell, float>();
    private Dictionary<LineCell, float> fCost = new Dictionary<LineCell, float>();

    public List<LineCell> FindPath(LineCell start, LineCell goal, int[] column = null)
    {
        if (column == null)
        {
            column = new int[] { 0, 1, 2, 3 };
        }

        startCell = start;
        goalCell = goal;

        OpenList.Clear();
        ClosedList.Clear();
        cameFrom.Clear();
        gCost.Clear();
        fCost.Clear();

        OpenList.Add(startCell);
        gCost[startCell] = 0;
        fCost[startCell] = DistanceBetweenCells(startCell, goalCell);

        while (OpenList.Count > 0)
        {
            LineCell current = GetLowestFCostCell(OpenList);

            if (current == goalCell)
            {
                return ReconstructPath(current);
            }

            OpenList.Remove(current);
            ClosedList.Add(current);

            foreach (LineCell neighbor in current.Neighbors)
            {
                if (neighbor == null || ClosedList.Contains(neighbor))
                {
                    continue;
                }
                if (!neighbor.IsMovablePredict(current))
                {
                    continue;
                }
                if (!column.Contains(neighbor.cellIndex.Item1))
                {
                    continue;
                }

                float tentativeGCost = gCost[current] + 1; // Assuming all moves have the same cost

                if (!OpenList.Contains(neighbor))
                {
                    OpenList.Add(neighbor);
                }
                else if (tentativeGCost >= gCost.GetValueOrDefault(neighbor, float.MaxValue))
                {
                    continue;
                }

                cameFrom[neighbor] = current;
                gCost[neighbor] = tentativeGCost;
                fCost[neighbor] = gCost[neighbor] + DistanceBetweenCells(neighbor, goalCell);
            }
        }

        // Return an empty path if no path is found
        return new List<LineCell>();
    }

    private float Heuristic(LineCell a, LineCell b)
    {
        // Manhattan distance in hex grid can be approximated with:
        return Mathf.Abs(a.cellIndex.Item1 - b.cellIndex.Item1) + Mathf.Abs(a.cellIndex.Item2 - b.cellIndex.Item2);
    }

    private LineCell GetLowestFCostCell(List<LineCell> cells)
    {
        LineCell lowest = cells[0];
        foreach (LineCell cell in cells)
        {
            if (fCost[cell] < fCost[lowest])
            {
                lowest = cell;
            }
        }
        return lowest;
    }

    private List<LineCell> ReconstructPath(LineCell current)
    {
        List<LineCell> path = new List<LineCell>();
        while (cameFrom.ContainsKey(current))
        {
            path.Add(current);
            current = cameFrom[current];
        }
        path.Reverse();
        return path;
    }

    public Vector3 OffsetToCube(int col, int row)
    {
        int x = col;
        int z = row - (col + (col & 1)) / 2;
        int y = -x - z;
        return new Vector3(x, y, z);
    }

    public float DistanceBetweenCells(LineCell cell1, LineCell cell2)
    {
        Vector3 cube1 = OffsetToCube(cell1.cellIndex.Item1, cell1.cellIndex.Item2);
        Vector3 cube2 = OffsetToCube(cell2.cellIndex.Item1, cell2.cellIndex.Item2);

        return (Mathf.Abs(cube1.x - cube2.x) + Mathf.Abs(cube1.y - cube2.y) + Mathf.Abs(cube1.z - cube2.z)) / 2;
    }


}
