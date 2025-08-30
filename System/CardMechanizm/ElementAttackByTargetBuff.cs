using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "ElementAttackByTargetBuff", menuName = "AbActive/Element/ElementAttackByTargetBuff")]
public class ElementAttackByTargetBuff : ElementAttack
{
    public Buff buff;

    
    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        if (isTrueDamage)
        {
            return target.TrueCalculation(InterNumber(num, caster) * (target.BuffManager.BuffNumber(buff)));
        }

        return target.AddCalculation(InterNumber(num, caster), elementType, caster.line) * (target.BuffManager.BuffNumber(buff));
    }
}
