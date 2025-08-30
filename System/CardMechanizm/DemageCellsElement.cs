using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "DemageCellsElement", menuName = "AbActive/Element/DemageCellsElement")]
public class DemageCellsElement : ElementAttack
{
    public EffectType Etype;

    

    public override void Activate(int num, LineCell target, Structure caster)
    {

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
