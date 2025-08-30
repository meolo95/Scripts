using Demo_Project;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


[System.Serializable]
[CreateAssetMenu(fileName = "CleavingAttackByTargetBuff", menuName = "AbActive/Cleaving/CleavingAttackByTargetBuff")]
public class CleavingAttackByTargetBuff : ElementCleaving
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