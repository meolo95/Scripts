using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "IfTargetElement", menuName = "AbActive/If/IfTargetElement")]
public class IfTargetElement : AbActive
{
    
    public override bool If(LineCell target)
    {
        if (target.GetStructure().GetElementType == elementType)
        {
            return true;
        }
        return false;
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        return If(target);
    }

}
