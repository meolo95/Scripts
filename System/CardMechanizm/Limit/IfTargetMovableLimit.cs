using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfTargetMovableLimit", menuName = "LimitSO/IfTargetMovableLimit")]
public class IfTargetMovableLimit : CardLimit
{

    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (target.IsMovable())
        {
            return true;
        }
        return false;
    }
}
