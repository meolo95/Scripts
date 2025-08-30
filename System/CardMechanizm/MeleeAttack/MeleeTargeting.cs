using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


[System.Serializable]
[CreateAssetMenu(fileName = "MeleeTargeting", menuName = "AbActive/Melee/MeleeTargeting")]
public class MeleeTargeting : Melees
{

    public override void Activate(int num, LineCell target, Structure caster)
    {
        EffectActive(target.GetStructure(), caster);
        target.GetStructure().GetDemageByCaster(ReturnNumber(num, target.GetStructure(), caster), caster);
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        foreach (LineCell cell in Targets(target, activeTargets, caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumber(StrengthNumber(100, caster), cell.GetStructure(), caster), elementType);
            }
        }
        return true;
    }

}
