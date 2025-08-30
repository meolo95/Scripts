using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetMaxHP", menuName = "AbActive/GetMaxHP")]
public class GetMaxHP : AbActive
{
    public bool isSquare;
    public bool isMinus;
    public override void Activate(int num, Structure caster)
    {
        if (isSquare)
        {
            caster.MaxHp *= num;
            return;
        }

        if (isMinus)
        {
            num = -num;
        }

        caster.MaxHp += num;
    }
}
