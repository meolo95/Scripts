using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GiveMaxHP", menuName = "AbActive/GiveMaxHP")]
public class GiveMaxHp : AbActive
{
    public bool isMinus;

    public override void Activate(int num, LineCell target, Structure caster)
    {

        if (isMinus)
        {
            num = -num;
        }
        EffectActive(target.GetStructure(), caster);
        target.GetStructure().MaxHpManu(num);
    }
}
