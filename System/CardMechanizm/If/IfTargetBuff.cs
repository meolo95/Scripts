using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfTargetBuff", menuName = "AbActive/If/IfTargetBuff")]
public class IfTargetBuff : AbActive
{
    public Buff buff;
    public override bool If(LineCell target)
    {
        if (target.IsActive())
        {
            if (target.GetStructure().BuffManager.BuffNumber(buff) > 0)
            {
                return true;
            }
            return false;
        }
        return false;
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        return If(target);
    }
}
