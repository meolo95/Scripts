using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetShieldByHand", menuName = "AbActive/Shield/GetShieldByHand")]
public class GetShieldByHand : GetShield
{
    public override int InterNumber(int input, Structure caster)
    {
        return caster.ShieldCalculation(input * CardManager.Instance.Hand.Count);
    }

}
