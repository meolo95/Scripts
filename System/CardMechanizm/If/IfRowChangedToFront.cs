using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfRowChangedToFront", menuName = "AbActive/If/IfRowChangedToFront")]
public class IfRowChangedToFront : AbActive
{
    public override bool If(LineCell start, LineCell end)
    {
        

        if (start.cellIndex.Item1 > 1)
        {
            if (end.cellIndex.Item1 <= 1)
            {
                Debug.Log("FrontTrue");
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    public override bool Predict(int num, Structure caster)
    {
        return If(num, caster);
    }

}
