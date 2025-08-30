using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "SetDebuffUsable", menuName = "AbActive/SetDebuffUsable")]
public class SetDebuffUsable : AbActive
{

    public bool IsPossible;

    public override int InterNumber(int input, Structure caster)
    {
        return input;
    }
    public override void Activate(int num, Structure caster)
    {
        caster.isDebuffUsable = IsPossible;

    }
}
