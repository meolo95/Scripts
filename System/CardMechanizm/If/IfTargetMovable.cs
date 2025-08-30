using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfTargetMovable", menuName = "AbActive/If/IfTargetMovable")]
public class IfTargetMovable : AbActive
{

    public override bool If(LineCell target)
    {
        if (target.IsMovable())
        {
            return true;
        }
        return false;
    }

    public override bool Predict(int num, LineCell target)
    {
        return If(target);
    }

}
