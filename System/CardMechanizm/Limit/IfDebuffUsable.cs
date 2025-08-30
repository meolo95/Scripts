using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfDebuffUsable", menuName = "LimitSO/IfDebuffUsable")]
public class IfDebuffUsable : CardLimit
{

    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (caster.isDebuffUsable)
        {
            return true;
        }
        return false;
    }
}
