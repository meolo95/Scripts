using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfCasterLine", menuName = "AbActive/If/IfCasterLine")]
public class IfCasterLine : AbActive
{

    public Line line;
    public override bool If(int number, Structure caster)
    {
        if (caster.line == line)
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
