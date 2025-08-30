using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetShield", menuName = "AbActive/Shield/GetShield")]
public class GetShield : Shield
{
    public override int InterNumber(int input, Structure caster)
    {
        return caster.ShieldCalculation(input);
    }
    public override int ReturnNumber(int input, Structure caster)
    {
        return InterNumber(input, caster);
    }
    public override void Activate(int num, Structure caster)
    {
        EffectActive(caster, caster);
        ShieldEffect(caster, caster);

        caster.UpShield(ReturnNumber(num, caster));
    }

}
