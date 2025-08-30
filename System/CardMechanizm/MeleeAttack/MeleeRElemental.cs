using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MeleeRElemental", menuName = "AbActive/Melee/MeleeRElemental")]
public class MeleeRElemental : MeleeElement
{
    public int addInput;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return caster.casterMeleeCalculation(elementType, Utils.GetRandomIndex(input, input + addInput), isReversed);
    }
    public override int InterNumber(int input, Structure caster)
    {
        return caster.casterMeleeCalculation(elementType, Utils.GetRandomIndex(input, input + addInput));
    }
    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        return target.AddMeleeCalculation(InterNumber(num, caster), elementType);
    }
}
