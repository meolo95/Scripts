using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MeleeElementKillMaxHp", menuName = "AbActive/Melee/MeleeElementKillMaxHp")]
public class MeleeElementKillMaxHp : MeleeElement
{
    public int addNumber;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return caster.casterMeleeCalculation(elementType, input , isReversed);
    }
    public override int InterNumber(int input, Structure caster)
    {
        return caster.casterMeleeCalculation(elementType, input );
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
                    Structure target = cell.GetStructure();
                    EffectActive(cell.GetStructure(), caster);
                    cell.GetStructure().GetDemageByCaster(ReturnNumber(num, cell.GetStructure(), caster), caster, true, isPiercing);

                    if (target.state == State.Die)
                    {
                        caster.MaxHpManu(addNumber);
                    }

                    break;
                }
            }
        }

    }

}
