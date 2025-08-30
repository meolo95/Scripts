using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "IfCasterElement", menuName = "AbActive/If/IfCasterElement")]
public class IfCasterElement : AbActive
{
    
    public override bool If(int input, Structure caster)
    {
        if (caster == null)
        {
            return false;
        }

        if (caster.GetElementType == elementType)
        {
            return true;
        }
        return false;
    }

    public override bool Predict(int num, Structure caster)
    {
        return If(num, caster);
    }

}
