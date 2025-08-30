using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MeleeElementKillStack", menuName = "AbActive/Melee/MeleeElementKillStack")]
public class MeleeElementKillStack : MeleeElement
{
    public int addNumber;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return caster.casterMeleeCalculation(elementType, input + StageManager.Instance.activeInformation.activeKillStack, isReversed);
    }
    public override int InterNumber(int input, Structure caster)
    {
        return caster.casterMeleeCalculation(elementType, input + StageManager.Instance.activeInformation.activeKillStack);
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
                        StageManager.Instance.activeInformation.activeKillStack += addNumber;
                    }

                    break;
                }
            }
        }

    }

}
