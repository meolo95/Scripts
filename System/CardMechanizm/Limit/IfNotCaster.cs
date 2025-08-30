using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfNotCaster", menuName = "LimitSO/IfNotCaster")]
public class IfNotCaster : CardLimit
{
    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (target.GetStructure() != caster)
        {
            return true;
        }
        return false;
    }
}
