using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

[CreateAssetMenu(fileName = "MeleeElementByBuffCell", menuName = "AbActive/Melee/MeleeElementByBuffCell")]
public class MeleeElementByBuffCell : MeleeElementCell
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
