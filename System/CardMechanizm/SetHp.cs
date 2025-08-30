using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "SetHp", menuName = "AbActive/SetHp")]
public class SetHp : AbActive
{

    public override void Activate(int num, Structure caster)
    {
        caster.SetHp(num);

    }
}
