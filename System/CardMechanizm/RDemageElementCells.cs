using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "RDemageElementCells", menuName = "AbActive/Element/RDemageElementCells")]
public class RDemageElementCells : RDemageElement
{
    public EffectType Etype;

    public override void Activate(int num, LineCell target, Structure caster)
    {
        List<LineCell> cells = Targets(target, activeTargets, caster);

        if (Etype == EffectType.AllAtOnce)
        {
            EffectActive(target.GetStructure(), caster);
        }
        CellsActivate(Etype, num, DamageApplyTogether, caster, target, AfterHit);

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
