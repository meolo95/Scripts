using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "UseShield", menuName = "AbActive/UseShield")]
public class UseShield : AbActive
{
    public override void Activate(int num, Structure caster)
    {
        EffectActive(caster, caster);
        caster.DownShield(num);
    }

}