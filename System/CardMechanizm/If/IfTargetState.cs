using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfTargetState", menuName = "AbActive/If/IfTargetState")]
public class IfTargetState : AbActive
{
    public State state;
    public override bool If(LineCell target)
    {
        if ( !target.IsActive())
        {
            return false;
        }

        if (target.GetStructure().state == state)
        {
            return true;
        }
        return false;
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        return If(target);
    }

}
