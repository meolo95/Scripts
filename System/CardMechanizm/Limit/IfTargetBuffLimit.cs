using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfTargetBuffLimit", menuName = "LimitSO/IfTargetBuffLimit")]
public class IfTargetBuffLimit : CardLimit
{
    public Buff buff;
    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (target.IsActive())
        {
            if (target.GetStructure().BuffManager.BuffNumber(buff) > 0)
            {
                return true;
            }
            return false;
        }
        return false;
    }
}
