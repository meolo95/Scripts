using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetShieldByBuff", menuName = "AbActive/GetShieldByBuff")]
public class GetShieldByBuff : GetShield
{
    public Buff buff;

    public override int InterNumber(int input, Structure caster)
    {
        return caster.ShieldCalculation(caster.BuffManager.BuffNumber(buff));
    }


}
