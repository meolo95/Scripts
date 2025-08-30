using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "ShieldAttack", menuName = "AbActive/Element/ShieldAttack")]
public class ShieldAttack : ElementAttack
{

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        if (isTrueDamage)
        {
            return caster.Shield;
        }

        return caster.casterCalculation(elementType, caster.Shield, isReversed);
    }


    public override int InterNumber(int input, Structure caster)
    {
        if (isTrueDamage)
        {
            return caster.Shield;
        }

        return caster.casterCalculation(elementType, caster.Shield);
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
