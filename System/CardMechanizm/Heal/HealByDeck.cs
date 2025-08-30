using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "HealByDeck", menuName = "AbActive/Heal/HealByDeck")]
public class HealByDeck : Heal
{


    public override int InterNumber(int input, Structure caster)
    {
        return CardManager.Instance.Deck.Count;
    }
    
}
