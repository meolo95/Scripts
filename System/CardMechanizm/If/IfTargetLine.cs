using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfTargetLine", menuName = "AbActive/If/IfTargetLine")]
public class IfTargetLine : AbActive
{

    public Line line;
    public override bool If(LineCell target)
    {
        if (target.GetStructure().line == line)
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
