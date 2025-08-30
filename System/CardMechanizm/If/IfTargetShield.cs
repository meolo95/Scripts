using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfTargetShield", menuName = "AbActive/If/IfTargetShield")]
public class IfTargetShield : AbActive
{

    public override bool If(int number, Structure target, Structure caster)
    {
        if (target == null)
        {
            Debug.Log("TargetNull-IfTargetShield");
            return false;
        }

        if (target.Shield >= number)
        {
            return true;
        }
        return false;
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        return If(num, caster, target.GetStructure());
    }

}
