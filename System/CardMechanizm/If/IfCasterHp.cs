using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfCasterHp", menuName = "AbActive/If/IfCasterHp")]
public class IfCasterHp : AbActive
{


    public override bool If(int number, Structure caster)
    {
        if (caster.Hp >= number)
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
