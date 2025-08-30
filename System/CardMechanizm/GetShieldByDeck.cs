using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GiveShieldByDeck", menuName = "AbActive/Shield/GiveShieldByDeck")]
public class GiveShieldByDeck : GiveShield
{
    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        return target.ShieldCalculation(InterNumber(input, caster));
    }
    public override int InterNumber(int input, Structure caster)
    {
        return CardManager.Instance.Deck.Count;
    }

}
