using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "DemageByBuff", menuName = "AbActive/Element/DemageByBuff")]
public class DemageByBuff : ElementAttack
{
    public Buff buff;
    public bool isMultiple;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        if (isMultiple)
        {
            if (isTrueDamage)
            {
                return caster.BuffManager.BuffNumber(buff) * input;
            }
            return caster.casterCalculation(elementType, caster.BuffManager.BuffNumber(buff) * input, isReversed);
        }

        if (isTrueDamage)
        {
            return caster.BuffManager.BuffNumber(buff);
        }
        return caster.casterCalculation(elementType, caster.BuffManager.BuffNumber(buff), isReversed);
    }

    public override int InterNumber(int input, Structure caster)
    {
        if (isMultiple)
        {
            if (isTrueDamage)
            {
                return caster.BuffManager.BuffNumber(buff) * input;
            }
            return caster.casterCalculation(elementType, caster.BuffManager.BuffNumber(buff) * input);
        }

        if (isTrueDamage)
        {
            return caster.BuffManager.BuffNumber(buff);
        }
        return caster.casterCalculation(elementType, caster.BuffManager.BuffNumber(buff));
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
