using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "ElementAttack", menuName = "AbActive/Element/ElementAttack")]
public class ElementAttack : AbActive
{

    public bool isTrueDamage;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        if (isTrueDamage)
        {
            return input;
        }
        else
        {
            return caster.casterCalculation(elementType, input, isReversed);
        }
    }

    public override int InterNumber(int input, Structure caster)
    {
        if (isTrueDamage)
        {
            return input;
        }
        else
        {
            return caster.casterCalculation(elementType, input);
        }
    }

    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        if (isTrueDamage)
        {
            return target.TrueCalculation(InterNumber(num, caster));
        }
        return target.AddCalculation(InterNumber(num, caster), elementType, caster.line);
    }

    public override void Activate(int num, LineCell target, Structure caster)
    {
        if (target != null)
        {
        }

        EffectActive(target.GetStructure(), caster);
        target.GetStructure().GetDemageByCaster(ReturnNumber(num, target.GetStructure(), caster), caster);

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
