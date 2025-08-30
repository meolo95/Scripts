using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfTargetHpPlayer", menuName = "LimitSO/IfTargetHpPlayer")]
public class IfTargetHpPlayer : CardLimit
{
    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (target.IsActive())
        {
            if (target.GetStructure().Hp < caster.Hp)
            {
                return true;
            }
            return false;
        }
        return false;
    }
}
