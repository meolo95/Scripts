using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IfEnemy", menuName = "LimitSO/IfEnemy")]
public class IfEnemy : CardLimit
{
    public bool isEqual;
    public StructureType type;

    public override bool IsPossible(LineCell target, Structure caster)
    {
        if (target == null)
        {
            return false;
        }
        if (target.GetStructure() == null)
        {
            return false;
        }

        if (isEqual)
        {
            if (target.GetStructure().structureType == type)
            {
                return true;
            }
            return false;
        }
        else
        {
            if (target.GetStructure().structureType != type)
            {
                return true;
            }
            return false;
        }
    }
}
