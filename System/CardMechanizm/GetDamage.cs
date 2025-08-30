using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetDemage", menuName = "AbActive/GetDemage")]
public class GetDemage : AbActive
{

    public override void Activate(int num, Structure caster)
    {
        EffectActive(caster, caster);
        caster.GetDemage(num);
    }
}