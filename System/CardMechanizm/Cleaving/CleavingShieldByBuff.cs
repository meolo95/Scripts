using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingShieldByBuff", menuName = "AbActive/Cleaving/CleavingShieldByBuff")]
public class CleavingShieldByBuff : CleavingShield
{

    public Buff buff;

    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        return target.ShieldCalculation(target.BuffManager.BuffNumber(buff));
    }

    public override void ShieldEffectNoTime(Structure caster)
    {
        foreach (LineCell cell in Targets(caster))
        {
            if (cell.IsActive())
            {
                if (cell.GetStructure().BuffManager.BuffNumber(buff) > 0)
                {
                    EffectActiveNoTime(cell.GetStructure(), caster, shieldEffect);
                }
            }
        }
        DoNothing(shieldEffect);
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
                if (cell.IsActive())
                {
                    if (cell.GetStructure().BuffManager.BuffNumber(buff) > 0)
                    {
                        cells.Add(cell);
                        if (Etype == EffectType.OneByOne)
                            EffectActive(cell.GetStructure(), caster);
                        apply?.Invoke(cell, input, caster);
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
                    if (cell.GetStructure().BuffManager.BuffNumber(buff) > 0)
                    {
                        cells.Add(cell);
                        EffectActiveNoTime(cell.GetStructure(), caster);
                    }
                }
            }
            DoNothing(effect);

            foreach (LineCell cell in cells)
            {
                if (cell.IsActive())
                {
                    if (cell.GetStructure().BuffManager.BuffNumber(buff) > 0)
                    {
                        apply?.Invoke(cell, input, caster);
                    }
                        
                }
            }
        }


        if (Etype == EffectType.AllAtOnce)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive())
                {
                    if (cell.GetStructure().BuffManager.BuffNumber(buff) > 0)
                    {
                        cells.Add(cell);
                        apply?.Invoke(cell, input, caster);
                    }

                    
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
}
