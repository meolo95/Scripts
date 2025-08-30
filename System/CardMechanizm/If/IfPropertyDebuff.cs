using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "IfPropertyDebuff", menuName = "AbActive/If/IfPropertyDebuff")]
public class IfPropertyDebuff : AbActive
{

    public override bool If(int input, Property property)
    {
       if (property.isCurse)
        {
            return true;
        }
        return false;
    }


}
