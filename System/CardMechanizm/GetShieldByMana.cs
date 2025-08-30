using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetShieldByMana", menuName = "AbActive/Shield/GetShieldByMana")]
public class GetShieldByMana : GetShield
{

    public override int InterNumber(int input, Structure caster)
    {
        return caster.ShieldCalculation(input) * PlayerManager.Instance.pStructure.Mana;
    }

}
