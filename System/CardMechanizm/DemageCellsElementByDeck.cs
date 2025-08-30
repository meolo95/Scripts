using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "DemageCellsElementByDeck", menuName = "AbActive/Element/DemageCellsElementByDeck")]
public class DemageCellsElementByDeck : DemageCellsElement
{
    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        if (isTrueDamage)
        {
            return CardManager.Instance.Deck.Count;
        }
        return caster.casterCalculation(elementType, CardManager.Instance.Deck.Count, isReversed);
    }

    public override int InterNumber(int input, Structure caster)
    {
        if (isTrueDamage)
        {
            return CardManager.Instance.Deck.Count;
        }
        return caster.casterCalculation(elementType, CardManager.Instance.Deck.Count);
    }
    
}
