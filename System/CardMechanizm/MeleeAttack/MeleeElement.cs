using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MeleeElement", menuName = "AbActive/Melee/MeleeElement")]
public class MeleeElement : Melees
{
    public bool isPiercing;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return caster.casterMeleeCalculation(elementType, input, isReversed);
    }
    public override int InterNumber(int input, Structure caster)
    {
        return caster.casterMeleeCalculation(elementType, input);
    }
    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        return target.AddMeleeCalculation(InterNumber(num, caster), elementType);
    }

    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

        if (cells != null)
        {
            foreach (LineCell cell in cells)
            {
                if (cell.IsActive())
                {
                    EffectActive(cell.GetStructure(), caster);
                    cell.GetStructure().GetDemageByCaster(ReturnNumber(num, cell.GetStructure(), caster), caster, true, isPiercing);
                    break;
                }
            }
        }

    }

    public override bool Predict(int num, Structure caster)
    {
        foreach (LineCell cell in Targets(caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumber(StrengthNumber(100, caster), cell.GetStructure(), caster), elementType);
                break;
            }
        }
        return true;
    }

}
