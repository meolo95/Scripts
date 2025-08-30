using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

[CreateAssetMenu(fileName = "MeleeElementCell", menuName = "AbActive/Melee/MeleeElementCell")]
public class MeleeElementCell : MeleeElement
{

    public EffectType Etype;


    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

        if (cells.Count > 0)
        {
            if (Etype == EffectType.AllAtOnce)
            {
                EffectActive(cells[0].GetStructure(), caster);
            }

            CellsActivate(Etype, num, DamageApplyTogether, caster, null, AfterHit, true);
        }


    }

    public override bool Predict(int num, Structure caster)
    {
        foreach (LineCell cell in Targets(caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumber(StrengthNumber(100, caster), cell.GetStructure(), caster), elementType);
            }
        }
        return true;
    }

    public override List<LineCell> Targets(Structure caster)
    {
        List<LineCell> temp = new List<LineCell>();

        if (caster.IsEquipped(163) || caster.BuffManager.BuffNumber(Buff.Assassination) > 0)
        {
            foreach (var cell in caster.cell.row.OpposeRow.BackCells(caster.cell, 0))
            {
                //temp.Add(cell);
                if (cell.isActive)
                {
                    temp = cell.row.CellByXY(cell, activeTargets.xy);
                    return temp;
                }
            }
            return temp;
        }

        foreach (var cell in caster.cell.row.OpposeRow.FrontCells(caster.cell, 4))
        {
            if (cell.isActive)
            {
                temp = cell.row.CellByXY(cell, activeTargets.xy);
                return temp;
            }
        }

        return temp;
    }
}
