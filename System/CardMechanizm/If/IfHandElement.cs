using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfHandElement", menuName = "AbActive/If/IfHandElement")]
public class IfHandElement : AbActive
{

    public override bool If()
    {
        List<CardStructure> cards = CardManager.Instance.Hand;
        foreach (var card in cards)
        { 
            if (card.property.cardElemental != elementType)
            {
                return false;
            }
        }
        return true;
    }

}
