using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MeleeElementByTargetBuff", menuName = "AbActive/Melee/MeleeElementByTargetBuff")]
public class MeleeElementByTargetBuff : MeleeElement
{
    public Buff buff;


    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        return target.AddMeleeCalculation(InterNumber(num, caster), elementType) * (target.BuffManager.BuffNumber(buff));
    }
}
