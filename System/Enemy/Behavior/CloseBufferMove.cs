using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "CloseBufferMove", menuName = "MovingType/CloseBufferMove")]
public class CloseBufferMove : MovingType
{

    AStarPathfinding AStar = new AStarPathfinding();
    public override LineCell CheckToCell(Structure caster)
    {
        return MoveDecision(caster);
    }


    public bool IsNeighborExist(Structure caster)
    {
        foreach (var cell in caster.cell.Neighbors)
        {
            if (cell.IsActive())
            {
                return false;
                
            }
        }
        return MoveDecision(caster);
    }



    public override LineCell MoveDecision(Structure caster)
    {
        int direction = 0;
        List<LineCell> temp = new List<LineCell>(caster.cell.Neighbors);
        Dictionary<LineCell, float> LineCellByDistanceByAllies = new Dictionary<LineCell, float>();
        Dictionary<LineCell, float> LineCellByNeighbors = new Dictionary<LineCell, float>();

        //LineCell target = null;

        //temp = caster.cell.Neighbors;

        foreach (var cell in caster.cell.row.AllCells)
        {
            int activeNumber = 0;
            foreach (var activeCell in cell.Neighbors)
            {
                if (activeCell.IsActive() && activeCell != caster.cell)
                {
                    activeNumber++;
                }
            }
            if (activeNumber != 0)
            {
                LineCellByNeighbors.Add(cell, activeNumber);
            }
        }

        var sortedLineCellsByNeighbors = LineCellByNeighbors.OrderByDescending(pair => pair.Value)
                                      .ToList();
        int shortestPathLength = int.MaxValue;
        LineCell bestCell = null;
        List<LineCell> path = new List<LineCell>();
        foreach (var cell in sortedLineCellsByNeighbors)
        {
            if (cell.Value == sortedLineCellsByNeighbors[0].Value)
            {
                path = AStar.FindPath(caster.cell, cell.Key);

                if (path.Count > 0) // Valid path found
                {
                    int pathLength = path.Count; // Length of the path

                    if (pathLength < shortestPathLength)
                    {
                        shortestPathLength = pathLength;
                        bestCell = cell.Key;
                    }
                }
            }
        }

        if (bestCell != null)
        {
            if (bestCell != caster.cell)
            {
                path = AStar.FindPath(caster.cell, bestCell);


                return path[0];
            }
            
        }
        else
        {
            return IfFailed(caster);
        }


        return null;
        
    }

    LineCell IfFailed(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>(caster.cell.Neighbors);
        Dictionary<LineCell, float> LineCellByDistanceByAllies = new Dictionary<LineCell, float>();
        Dictionary<LineCell, float> LineCellByNeighbors = new Dictionary<LineCell, float>();

        //LineCell target = null;

        //temp = caster.cell.Neighbors;

        foreach (var cell in temp)
        {
            float minDistance = 9999;
            if (cell.IsMovablePredict(caster.cell))
            {
                foreach (var targetcell in caster.cell.row.AllCells)
                {
                    if (targetcell.IsActive())
                    {
                        if (targetcell != caster.cell)
                        {
                            if (targetcell != cell)
                            {
                                if (minDistance > AStar.DistanceBetweenCells(cell, targetcell))
                                {
                                    minDistance = AStar.DistanceBetweenCells(cell, targetcell);
                                    Debug.Log(minDistance + " : From " + targetcell.cellIndex.Item1 + ", " + targetcell.cellIndex.Item2 + " to " + cell.cellIndex.Item1 + ", " + cell.cellIndex.Item2);
                                }
                            }
                        }
                    }
                }
                if (minDistance != 9999)
                {
                    LineCellByDistanceByAllies.Add(cell, minDistance);
                }
            }
        }
        LineCell tempcell = caster.cell;
        var sortedLineCells = LineCellByDistanceByAllies.OrderBy(pair => pair.Value)
                                      .ToList();
        if (sortedLineCells.Count > 0)
        {
            if (sortedLineCells[0].Key != caster.cell)
            {
                return sortedLineCells[0].Key;
            }
        }

        return null;
    }
}
