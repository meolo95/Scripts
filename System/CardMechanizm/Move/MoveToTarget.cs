using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "MoveToTarget", menuName = "AbActive/MoveToTarget")]
public class MoveToTarget : AbActive
{
    public override void Activate(int num, LineCell cell, Structure caster)
    {
        LineCell tempcell = caster.cell;
        tempcell.row.MoveCellToCell(tempcell, cell);
    }

    

}

