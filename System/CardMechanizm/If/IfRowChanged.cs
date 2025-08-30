using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfRowChanged", menuName = "AbActive/If/IfRowChanged")]
public class IfRowChanged : AbActive
{
    public override bool If(LineCell start, LineCell end)
    {
        if (start.cellIndex.Item1 <= 1)
        {
            if (end.cellIndex.Item1 <= 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            if (end.cellIndex.Item1 <= 1)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }

    public override bool Predict(int num, Structure caster)
    {
        return If(num, caster);
    }

}
