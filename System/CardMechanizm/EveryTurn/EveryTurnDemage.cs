using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "EveryTurnDemage", menuName = "AbActive/EveryTurnDemage")]
public class EveryTurnDemage : ElementAttack
{
    public EffectType Etype;

    
    public override void Activate(int num, LineCell target, Structure caster)
    {
        caster.cell.row.TurnEnd += () => Field(target, caster, num);
    }

    public void Field(LineCell target, Structure caster, int input)
    {
        CellsActivate(Etype, input, DamageApplyTogether, caster, target, AfterHit);
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        foreach (LineCell cell in Targets(target, activeTargets, caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumber(ForceNumber(100, caster), cell.GetStructure(), caster), elementType);
            }
        }
        return true;
    }

}
