using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "HunterMove", menuName = "MovingType/HunterMove")]
public class HunterMove : MovingType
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
                return MoveDecision(caster);
            }
        }
        return false;
    }



    public override LineCell MoveDecision(Structure caster)
    {
        int direction = 0;
        List<LineCell> temp = new List<LineCell>(caster.cell.Neighbors);
        Dictionary<LineCell, float> LineCellByDistanceByAllies = new Dictionary<LineCell, float>();
        //LineCell target = null;

        //temp = caster.cell.Neighbors;
        temp.Add(caster.cell);

        foreach (var cell in temp)
        {
            float minDistance = 9999;
            if (cell.IsMovablePredict(caster.cell) || cell == caster.cell)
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
                                }
                            }
                        }
                    }
                }

                LineCellByDistanceByAllies.TryAdd(cell, minDistance);
            }
            
        }
        LineCell tempcell = caster.cell;
        var sortedLineCells = LineCellByDistanceByAllies.OrderByDescending(pair => pair.Value)
                                      .ToList();
        if (sortedLineCells.Count > 0)
        {
            if (sortedLineCells[0].Key != caster.cell)
            {
                //tempcell.row.MoveCellToCell(tempcell, sortedLineCells[0].Key);

                return sortedLineCells[0].Key;
            }
        }


        return null;
    }
}
