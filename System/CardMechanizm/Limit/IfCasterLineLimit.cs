using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfCasterLineLimit", menuName = "LimitSO/IfCasterLineLimit")]
public class IfCasterLineLimit : CardLimit
{

    public Line line;
    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (caster.line == line)
        {
            return true;
        }
        return false;
    }
}
