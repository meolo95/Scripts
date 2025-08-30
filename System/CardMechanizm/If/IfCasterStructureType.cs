using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfCasterStructureType", menuName = "AbActive/If/IfCasterStructureType")]
public class IfCasterStructureType : AbActive
{
    public StructureType sType;
    public bool Equal;
    
    public override bool If(int input, Structure caster)
    {
        if (caster.cell == null)
        {
            return false;
        }

        if (!caster.cell.IsActive())
        {
            return false;
        }

        if (Equal)
        {
            if (caster.structureType == sType)
            {
                return true;
            }
            return false;
        }
        else
        {
            if (caster.structureType != sType)
            {
                return true;
            }
            return false;
        }
    }

    public override bool Predict(int num, Structure caster)
    {
        return If(num, caster);
    }

}
