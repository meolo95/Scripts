using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "BuffTransfer", menuName = "AbActive/BuffTransfer")]
public class BuffTransfer : AbActive
{
    public Buff buff;

    public override int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return caster.casterCalculation(elementType, input, isReversed);
    }

    public override int InterNumber(int input, Structure caster)
    {
        return caster.casterCalculation(elementType, input);
    }
    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        return target.AddCalculation(InterNumber(num, caster), elementType, caster.line);
    }

    public override void Activate(int num, LineCell target, Structure caster)
    {
        List<LineCell> cells = Targets(target, activeTargets, caster);
        int buffCount = target.GetStructure().BuffManager.BuffNumber(buff);

        EffectActive(target.GetStructure(), caster);
        target.GetStructure().GetDemageByCaster(ReturnNumber(num, target.GetStructure(), caster), caster);

        if (!target.IsActive())
        {
            cells.Remove(target);
            Structure temp = null;
            if (cells.Count != 0)
            {
                GetRandomTarget();
                EffectActive(temp, caster);
                temp.GiveBuff(buffCount, Buff.Burn);
            }

            void GetRandomTarget()
            {
                if (cells.Count > 0)
                {
                    int rand = Utils.GetRandomIndex(0, cells.Count);
                    if (cells[rand].IsActive())
                    {
                        temp = cells[rand].GetStructure();
                    }
                    else
                    {
                        GetRandomTarget();
                    }
                }
                
            }
        }
        
    }

    public override bool  Predict(int num, LineCell target, Structure caster)
    {
        foreach (LineCell cell in Targets(target, activeTargets, caster))
        {
            if (cell.IsActive())
            {
                //cell.GetStructure().PredicUISetUp(ReturnNumber(num, cell.GetStructure(), caster));
            }
        }
        target.GetStructure().PredicUISetUp(num, ReturnNumber(num, target.GetStructure(), caster), ReturnNumber(ForceNumber(100, caster), target.GetStructure(), caster), elementType);
        return true;
    }
}
