using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingBuffIsolate", menuName = "AbActive/Cleaving/CleavingBuffIsolate")]
public class CleavingBuffIsolate : CleavingBuff
{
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
                if (cell.IsActive() && cell.IsIsolated())
                {
                    cells.Add(cell);
                    apply?.Invoke(cell, input, buff);
                }
            }
        }


        if (Etype == EffectType.OneByOne)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive() && cell.IsIsolated())
                {
                    cells.Add(cell);
                    EffectActive(cell.GetStructure(), caster, addEffect);
                    apply?.Invoke(cell, input, buff);
                }
            }
        }



        if (Etype == EffectType.OneByOneAtOnce)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive() && cell.IsIsolated())
                {
                    cells.Add(cell);
                    EffectActiveNoTime(cell.GetStructure(), caster, addEffect);
                }
            }
            DoNothing(effect);

            foreach (LineCell cell in cells)
            {
                if (cell.IsActive() && cell.IsIsolated())
                {
                    apply?.Invoke(cell, input, buff);
                }
            }
        }

        if (Etype == EffectType.OneByOneBySequence)
        {
            Sequence sequence = DOTween.Sequence();

            List<Structure> targets = new List<Structure>();

            float addTime = 0.1f;

            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive() && cell.IsIsolated())
                {
                    cells.Add(cell);
                    targets.Add(cell.GetStructure());
                }
            }
            int count = cells.Count;

            EffectActiveSequence(targets, caster, addTime);

            DoNothing(effect, addTime * count);

            foreach (LineCell cell in cells)
            {
                if (cell.IsActive() && cell.IsIsolated())
                {
                    apply?.Invoke(cell, input, buff);
                }
            }
        }

    }
}
