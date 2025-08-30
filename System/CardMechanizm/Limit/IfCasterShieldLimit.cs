using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfCasterShieldLimit", menuName = "LimitSO/IfCasterShieldLimit")]
public class IfCasterShieldLimit : CardLimit
{

    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (caster.Shield >= Number)
        {
            return true;
        }
        return false;
    }
}
