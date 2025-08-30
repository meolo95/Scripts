using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "SetHealPossible", menuName = "AbActive/SetHealPossible")]
public class SetHealPossible : AbActive
{

    public bool IsPossible;

    public override void Activate(int num, Structure caster)
    {
        caster.isHealPossible = IsPossible;

    }
}
