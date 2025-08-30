using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "CasterFrontCellsElement", menuName = "AbActive/CasterFrontCellsElement")]
public class CasterFrontCellsElement : AbActive
{
    public EffectType Etype;
    public int length;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return caster.casterCalculation(elementType, input, isReversed);
    }

    public override int InterNumber(int input, Structure caster)
    {
        return caster.casterCalculation(elementType, input);
    }
    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        return target.AddCalculation(InterNumber(num, caster), elementType, caster.line);
    }

    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);
        if (Etype == EffectType.AllAtOnce)
        {
            if (cells.Count > 0)
            {
                EffectActive(caster, caster);
            }
        }
        CellsActivate(Etype, num, DamageApplyTogether, caster, null, AfterHit);

    }

    public override bool Predict(int num, Structure caster)
    {
        foreach (LineCell cell in Targets(caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumber(ForceNumber(100, caster), cell.GetStructure(), caster), elementType);
            }
        }
        return true;
    }

    public override List<LineCell> Targets(Structure caster)
    {
        return caster.cell.row.OpposeRow.CasterFrontAllRows(caster.cell, length);
    }
}
