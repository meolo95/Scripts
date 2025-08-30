using Demo_Project;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


[System.Serializable]
[CreateAssetMenu(fileName = "CleavingAttackByBuff", menuName = "AbActive/Cleaving/CleavingAttackByBuff")]
public class CleavingAttackByBuff : ElementCleaving
{
    public Buff buff;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        if (isTrueDamage)
        {
            return caster.BuffManager.BuffNumber(buff);
        }
        return caster.casterCalculation(elementType, caster.BuffManager.BuffNumber(buff), isReversed);
    }

    public override int InterNumber(int input, Structure caster)
    {
        if (isTrueDamage)
        {
            return caster.BuffManager.BuffNumber(buff);
        }

        return caster.casterCalculation(elementType, caster.BuffManager.BuffNumber(buff));
    }


}