using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingBuffByBuff", menuName = "AbActive/Cleaving/CleavingBuffByBuff")]
public class CleavingBuffByBuff : CleavingBuff
{
    public Buff targetBuff;

    public override int InterNumber(int input)
    {
        return input;
    }

    public override int ReturnNumber(int num, Structure target, Structure caster)
    {
        if (isMinus)
        {
            return InterNumber(target.BuffManager.BuffNumber(targetBuff)) * -1;
        }
        else
        {
            return InterNumber(target.BuffManager.BuffNumber(targetBuff));
        }
    }


    public override void Activate(int num, Structure caster)
    {

        if (eType == EffectType.AllAtOnce)
        {
            if (caster.isEnemy)
            {
                EffectActive(PlayerManager.Instance.middle, caster);
            }
            else
            {
                EffectActive(EnemyManager.Instance.middle, caster);
            }
        }
        CellsActivate(eType, num, buff, BuffApplyByTarget, caster);



    }


    public override void CellsActivate(EffectType Etype, int input, Buff buff, Action<LineCell, int, Buff> apply, Structure caster, LineCell target = null, EffectSO addEffect = null)
    {
        List<LineCell> cells = new List<LineCell>();

        List<LineCell> TargetCells = new List<LineCell>();


        if (target == null)
        {
            TargetCells = Targets(caster);
        }
        else
        {
            TargetCells = Targets(target, activeTargets, caster);
        }

        if (Etype == EffectType.AllAtOnce)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive())
                {
                    if (cell.GetStructure().BuffManager.BuffNumber(targetBuff) > 0 )
                    {
                        cells.Add(cell);
                        apply?.Invoke(cell, ReturnNumber(input, cell.GetStructure(), caster), buff);
                    }
                }
            }
        }


        if (Etype == EffectType.OneByOne)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive())
                {

                    if (cell.GetStructure().BuffManager.BuffNumber(targetBuff) > 0)
                    {
                        cells.Add(cell);
                        EffectActive(cell.GetStructure(), caster, addEffect);
                        apply?.Invoke(cell, ReturnNumber(input, cell.GetStructure(), caster), buff);
                    }

                }
            }
        }



        if (Etype == EffectType.OneByOneAtOnce)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive())
                {
                    if (cell.GetStructure().BuffManager.BuffNumber(targetBuff) > 0)
                    {
                        cells.Add(cell);
                        EffectActiveNoTime(cell.GetStructure(), caster, addEffect);
                    }
                }
            }
            DoNothing(effect);

            foreach (LineCell cell in cells)
            {
                if (cell.IsActive())
                {
                    apply?.Invoke(cell, ReturnNumber(input, cell.GetStructure(), caster), buff);
                }
            }
        }

    }
}
