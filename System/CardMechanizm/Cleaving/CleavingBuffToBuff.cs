using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingBuffToBuff", menuName = "AbActive/Cleaving/CleavingBuffToBuff")]
public class CleavingBuffToBuff : CleavingBuff
{
    public Buff targetBuff;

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
                        apply?.Invoke(cell, input, buff);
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
                        apply?.Invoke(cell, input, buff);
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
                    apply?.Invoke(cell, input, buff);
                }
            }
        }

    }
}
