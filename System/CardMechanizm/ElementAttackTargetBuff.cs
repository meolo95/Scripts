using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "ElementAttackTargetBuff", menuName = "AbActive/Element/ElementAttackTargetBuff")]
public class ElementAttackTargetBuff : ElementAttack
{
    public Buff buff;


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
            return target.TrueCalculation((InterNumber(target.BuffManager.BuffNumber(buff), caster))) * num;
        }

        return target.AddCalculation(InterNumber(target.BuffManager.BuffNumber(buff), caster), elementType, caster.line) * num;
    }

    public int ReturnNumberPreview(int num, Structure target, Structure caster)
    {

        if (isTrueDamage)
        {
            return target.TrueCalculation(InterNumber(num, caster));
        }
        return target.AddCalculation(InterNumber(num, caster), elementType, caster.line);
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        foreach (LineCell cell in Targets(target, activeTargets, caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumberPreview(100, cell.GetStructure(), caster), elementType);
            }
        }
        return true;
    }
}
