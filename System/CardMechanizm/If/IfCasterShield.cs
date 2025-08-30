using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfCasterShield", menuName = "AbActive/If/IfCasterShield")]
public class IfCasterShield : AbActive
{

    public override bool If(int number, Structure caster)
    {
        if (caster.Shield >= number)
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
