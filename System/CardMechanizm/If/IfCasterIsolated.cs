using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfCasterIsolated", menuName = "AbActive/If/IfCasterIsolated")]
public class IfCasterIsolated : AbActive
{
    public bool isAdjacent;


    public override bool If(int number, Structure caster)
    {
        if (caster.cell != null)
        {
            if (caster.cell.IsIsolated())
            {
                if (isAdjacent)
                {
                    return false;
                }
                return true;
            }
        }
        if (isAdjacent)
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
