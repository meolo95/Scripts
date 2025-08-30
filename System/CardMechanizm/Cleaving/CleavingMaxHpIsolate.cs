using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingMaxHpIsolate", menuName = "AbActive/Cleaving/CleavingMaxHpIsolate")]
public class CleavingMaxHpIsolate : AbActive
{
    public EffectType eType;
    public bool IsToAllies;
    public bool isPercent;

    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

        if (eType == EffectType.AllAtOnce)
        {
            EffectActive(caster, caster);
        }
        CellsActivate(eType, num, MaxHpApplyTogether, caster, null);
    }

    public void MaxHpApplyTogether(LineCell cell, int input, Structure caster)
    {
        cell.GetStructure().MaxHpManu(input, isPercent);
    }

    public override void CellsActivate(EffectType Etype, int input, Action<LineCell, int, Structure> apply, Structure caster, LineCell target = null, Action<LineCell, Structure, bool> afterApply = null, bool isMelee = false)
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

        if (Etype == EffectType.OneByOne)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive() && cell.IsIsolated())
                {
                    cells.Add(cell);
                    if (Etype == EffectType.OneByOne)
                        EffectActive(cell.GetStructure(), caster);
                    apply?.Invoke(cell, input, caster);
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
                    EffectActiveNoTime(cell.GetStructure(), caster);
                }
            }

            DoNothing(effect);

            foreach (LineCell cell in cells)
            {
                if (cell.IsActive() && cell.IsIsolated())
                {
                    apply?.Invoke(cell, input, caster);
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
                    apply?.Invoke(cell, input, caster);
                }
            }
        }


        if (Etype == EffectType.AllAtOnce)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive() && cell.IsIsolated())
                {
                    cells.Add(cell);
                    apply?.Invoke(cell, input, caster);
                }
            }
        }


        if (afterApply != null)
        {
            foreach (LineCell cell in cells)
            {
                afterApply?.Invoke(cell, caster, isMelee);
            }
        }
    }

    public List<LineCell> AbCells = new List<LineCell>();


    public override List<LineCell> Targets(Structure caster)
    {
        AbCells.Clear();
        if (IsToAllies)
        {
            AbCells.AddRange(caster.cell.row.AllCells);
            for (int i = AbCells.Count - 1; i >= 0; i--)
            {
                if (AbCells[i].GetStructure() == caster)
                {
                    //AbCells.RemoveAt(i);
                }
            }
        }
        else
        {
            AbCells.AddRange(caster.cell.row.OpposeRow.AllCells);
        }

        return AbCells;
    }

}

