using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfRowChangedToBack", menuName = "AbActive/If/IfRowChangedToBack")]
public class IfRowChangedToBack : AbActive
{
    public override bool If(LineCell start, LineCell end)
    {
        if (start.cellIndex.Item1 <= 1)
        {
            if (end.cellIndex.Item1 <= 1)
            {
                return false;
            }
            else
            {
                Debug.Log("BackTrue");
                return true;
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
