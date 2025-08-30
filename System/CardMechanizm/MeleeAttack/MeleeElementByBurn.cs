using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MeleeElementByBuff", menuName = "AbActive/Melee/MeleeElementByBuff")]
public class MeleeElementByBuff : MeleeElement
{
    public Buff buff;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return caster.casterMeleeCalculation(elementType, caster.BuffManager.BuffNumber(buff), isReversed);
    }

    public override int InterNumber(int input, Structure caster)
    {
        return caster.casterMeleeCalculation(elementType, caster.BuffManager.BuffNumber(buff));
    }

}
