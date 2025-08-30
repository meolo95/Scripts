using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GiveShieldByBuff", menuName = "AbActive/GiveShieldByBuff")]
public class GiveShieldByBuff : GiveShield
{
    public Buff buff;

    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        return target.ShieldCalculation(target.BuffManager.BuffNumber(buff));
    }


}

