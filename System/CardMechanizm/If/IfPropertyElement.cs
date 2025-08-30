using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfPropertyType", menuName = "AbActive/If/IfPropertyType")]
public class IfPropertyType : AbActive
{
    public override bool If(int input, Property property)
    {
        if (property.cardElemental == elementType)
        {
            return true;
        }
        return false;
    }


}
