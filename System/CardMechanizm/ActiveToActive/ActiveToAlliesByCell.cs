using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "ActiveToAlliesByCell", menuName = "AbActive/ActiveToAlliesByCell")]
public class ActiveToAlliesByCell : AbActive
{
    [SerializeField] AbActive active;

    public override void Activate(int num, Structure caster)
    {
        foreach (var cell in Targets(caster))
        {
            active.Activate(num, cell, caster);
        }
    }

    public override List<LineCell> Targets(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        temp = caster.cell.row.ActiveCellByXY(caster.cell, activeTargets.xy);
        return temp;
    }
}
