using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "FrontCellsElementDemage", menuName = "AbActive/FrontCellsElementDemage")]
public class FrontCellsElementDemage : AbActive
{
    public EffectType Etype;
    public int length;

    public bool isProjectile;

    public bool IsFromCaster;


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

        if (!IsFromCaster)
        {
            if (Etype == EffectType.AllAtOnce)
            {
                EffectActive(caster.cell.row.OpposeRow.FrontPos(caster.cell), caster.isEnemy);
            }
        }
        else
        {
            if (Etype == EffectType.AllAtOnce)
            {
                if (isProjectile)
                {
                    EffectActive(caster, caster);
                }
                EffectActive(caster, caster.isEnemy);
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
        return caster.cell.row.OpposeRow.FrontCells(caster.cell, length);
    }

}
