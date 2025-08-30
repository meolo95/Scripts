using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EqualSign { equal, more, less }

[System.Serializable]
[CreateAssetMenu(fileName = "IfPropertyCost", menuName = "AbActive/If/IfPropertyCost")]
public class IfPropertyCost : AbActive
{

    public EqualSign sign;
    public override bool If(int input, Property property)
    {
        if ( sign == EqualSign.equal)
        {
            if (property.Cost == input)
            {
                return true;
            }
            return false;
        }
        else if (sign == EqualSign.more)
        {
            if (property.Cost >= input)
            {
                return true;
            }
            return false;
        }
        else
        {
            if (property.Cost <= input)
            {
                return true;
            }
            return false;
        }
    }


}
