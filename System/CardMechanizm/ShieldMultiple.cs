using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "ShieldMultiple", menuName = "AbActive/Shield/ShieldMultiple")]
public class ShieldMultiple : GetShield
{
    public override int InterNumber(int input, Structure caster)
    {
        return caster.ShieldCalculation(caster.Shield * input);
    }


    public override void Activate(int num, Structure caster)
    {
        EffectActive(caster, caster);
        ShieldEffect(caster, caster);

        caster.UpShield(ReturnNumber(num, caster));
    }
}
