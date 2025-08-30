using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "ElementAttackByHero", menuName = "AbActive/Element/ElementAttackByHero")]
public class ElementAttackByHero : AbActive
{

    public int addNumber;
    public bool isTrueDamage;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        if (isTrueDamage)
        {
            return input;
        }
        else
        {
            return caster.casterCalculation(elementType, (input + (StageManager.Instance.activeInformation.heroSkillKillCount)) * (caster.BuffManager.BuffNumber(Buff.Casting) + 1), isReversed);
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
            return caster.casterCalculation(elementType, (input + (StageManager.Instance.activeInformation.heroSkillKillCount)) * (caster.BuffManager.BuffNumber(Buff.Casting) + 1));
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

    public override void Activate(int num, LineCell target, Structure caster)
    {
        if (target != null)
        {
            Debug.Log($"Target Null, cellIndex : {target.cellIndex.Item1}, {target.cellIndex.Item2}");
        }
        Structure targetStructure = target.GetStructure();
        EffectActive(target.GetStructure(), caster);
        targetStructure.GetDemageByCaster(ReturnNumber(num, target.GetStructure(), caster), caster);


        if (targetStructure.state == State.Die)
        {
            StageManager.Instance.activeInformation.heroSkillKillCount += addNumber;
        }
    }
    public override bool Predict(int num, LineCell target, Structure caster)
    {
        foreach (LineCell cell in Targets(target, activeTargets, caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumber(ForceNumber(100, caster), cell.GetStructure(), caster), elementType);
            }
        }
        return true;
    }
}
