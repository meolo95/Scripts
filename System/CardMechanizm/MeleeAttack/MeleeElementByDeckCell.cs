using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

[CreateAssetMenu(fileName = "MeleeElementByDeckCell", menuName = "AbActive/Melee/MeleeElementByDeckCell")]
public class MeleeElementByDeckCell : MeleeElementCell
{

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return caster.casterMeleeCalculation(elementType, CardManager.Instance.Deck.Count, isReversed);
    }
    public override int InterNumber(int input, Structure caster)
    {
        return caster.casterMeleeCalculation(elementType, CardManager.Instance.Deck.Count);
    }


}
