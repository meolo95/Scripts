using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "DemageRandomElementForStack", menuName = "AbActive/Element/DemageRandomElementForStack")]
public class DemageRandomElementForStack : DemageRandomElement
{

    public int addNumber;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        if (isTrueDamage)
        {
            return input;
        }
        else
        {
            return caster.casterCalculation(elementType, input + StageManager.Instance.activeInformation.activeKillStack, isReversed);
        }
    }

    public override int InterNumber(int input, Structure caster)
    {
        if (isTrueDamage)
        {
            return input;
        }
        else
        {
            return caster.casterCalculation(elementType, input + StageManager.Instance.activeInformation.activeStack);
        }
    }

    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        if (isTrueDamage)
        {
            return target.TrueCalculation(InterNumber(num, caster));
        }
        return target.AddCalculation(InterNumber(num, caster), elementType, caster.line);
    }

    public override void Activate(int num, Structure caster)
    {

        List<LineCell> cells = Targets(caster);

        if (cells.Count > 0)
        {
            Structure Randomtarget = cells[Utils.GetRandomIndex(0, cells.Count)].GetStructure();
            EffectActive(Randomtarget, caster);
            Randomtarget.GetDemageByCaster(ReturnNumber(num, Randomtarget, caster), caster);

            if (Randomtarget.state == State.Die)
            {
                StageManager.Instance.activeInformation.activeStack += addNumber;
            }
        }
        
    }


}