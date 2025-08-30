using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

[CreateAssetMenu(fileName = "MeleeShieldAttack", menuName = "AbActive/Melee/MeleeShieldAttack")]
public class MeleeShieldAttack : MeleeElement
{

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return caster.casterMeleeCalculation(elementType, caster.Shield, isReversed);
    }
    public override int InterNumber(int input, Structure caster)
    {
        return caster.casterMeleeCalculation(elementType, caster.Shield);
    }

    
}
