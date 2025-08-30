using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfTargetStructureType", menuName = "AbActive/If/IfTargetStructureType")]
public class IfTargetStructureType : AbActive
{
    public StructureType sType;
    public bool Equal;
    
    public override bool If(LineCell target)
    {
        if (target == null)
        {
            return false;
        }

        if (!target.IsActive())
        {
            return false;
        }

        if (Equal)
        {
            if (target.GetStructure().structureType == sType)
            {
                return true;
            }
            return false;
        }
        else
        {
            if (target.GetStructure().structureType != sType)
            {
                return true;
            }
            return false;
        }
    }

    public override bool Predict(int num, LineCell target)
    {
        return If(target);
    }

}
