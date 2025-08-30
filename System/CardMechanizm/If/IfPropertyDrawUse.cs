using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "IfPropertyDrawUse", menuName = "AbActive/If/IfPropertyDrawUse")]
public class IfPropertyDrawUse : AbActive
{

    public override bool If(int input, Property property)
    {
       if (property.DrawActive)
        {
            return true;
        }
        return false;
    }


}
