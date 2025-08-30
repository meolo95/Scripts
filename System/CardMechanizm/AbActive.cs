using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
using DG.Tweening;

public enum EffectType { OneByOne, AllAtOnce, OneByOneAtOnce, OneByOneBySequence, none}

[System.Serializable]
public abstract class AbActive : ScriptableObject
{
    public EffectSO effect;
    public ActiveTargets activeTargets;

    public string Description;


    public ElementType elementType = ElementType.Normal;

    public virtual int ForceNumber(int input, Structure caster)
    {
        return caster.ForceNumber(input); 
    }
    public virtual int StrengthNumber(int input, Structure caster)
    {
        return caster.StrengthNumber(input);
    }


    public virtual int InterNumber(int input, Structure caster)
    {
        return -1;
    }

    public virtual int InterNumberPreview(int input, Structure caster, bool isReversed = false)
    {
        return -2;

        return InterNumber(input, caster);
    }


    public virtual int InterNumber(int input)
    {
        return -1;
    }

    #region targetOnNumber
    public virtual int ReturnNumber(int input)
    {
        return -1;
    }
    public virtual int ReturnNumber(int input, Structure caster)
    {
        return -1;
    }
    public virtual int ReturnNumber(int input, Structure target, Structure caster)
    {
        return -1;
    }
    public virtual int ReturnNumber(int input, List<Structure> targets, Structure caster)
    {
        return -1;
    }



    #endregion

    #region If

    public virtual bool If()
    {
        return true;
    }
    //public virtual bool If(Structure target)
    //{
        //return true;
    //}
    public virtual bool If(LineCell targetCell)
    {
        return true;
    }

    public virtual bool If(int number, Structure caster)
    {
        return true;
    }

    public virtual bool If(int number, Structure target, Structure caster)
    {
        return true;
    }

    public virtual bool If(int number, LineCell target, Structure caster)
    {
        return true;
    }

    public virtual bool If(int num)
    {
        return true;
    }

    public virtual bool If(LineCell start, LineCell end)
    {
        return true;
    }

    public virtual bool If(int input, Property property)
    {
        return true;
    }
    #endregion
    public virtual void Activate(int num)
    {

    }


    public virtual void Activate(int num, Structure caster)
    {

    }


    public virtual void Activate(int num, LineCell cell, Structure caster)
    {

    }

    public virtual void Activate(int num, Structure target, Structure caster)
    {

    }

    public virtual List<LineCell> Targets(LineCell cell, ActiveTargets actT, Structure caster)
    {

        List<LineCell> temp = new List<LineCell>();

        if (actT == null)
        {
            return temp;
        }


        if (cell != null)
        {
            return cell.row.CellByXY(cell, actT.xy);
        }
        return temp;
    }


    public virtual List<LineCell> Targets(Structure caster)
    {
        List<LineCell> temp = new List<LineCell> ();
        return temp;
    }




    public virtual bool Predict(int num, LineCell target, Structure caster)
    {
        return true;
    }

    public virtual bool Predict(int num, Structure caster)
    {
        return true;
    }

    public virtual bool Predict(int num, LineCell target)
    {
        return true;
    }

    #region effects



    public virtual void EffectActive(Structure target, Structure caster, EffectSO addEffect = null)
    {
        if (addEffect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => addEffect.Excute(target, caster), addEffect.Time);
            return;
        }

        if (effect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => effect.Excute(target, caster), effect.Time);
        }
    }

    public virtual void EffectActive(Structure caster, bool IsMinus)
    {
        if (effect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => effect.Excute(caster, IsMinus), effect.Time);
        }
    }

    public virtual void EffectActive(Vector3 pos, bool IsMinus)
    {
        if (effect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => effect.Excute(pos, IsMinus), effect.Time);
        }
    }

    public virtual void EffectActive(Structure caster, Structure target, Vector3 pos)
    {
        if (effect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => effect.Excute(caster, target, pos), effect.Time);
        }
    }

    public virtual void EffectActiveNoTime(Structure target, Structure caster, EffectSO addEffect = null)
    {
        if (addEffect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidAction(() => addEffect.Excute(target, caster));
            return;
        }

        if (effect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidAction(() => effect.Excute(target, caster));
        }
    }
    
    public virtual void EffectActiveSequence(List<Structure> targets, Structure caster, float gap, EffectSO addEffect = null)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() =>
        {
            Sequence seq = DOTween.Sequence();

            for (int i = 0; i < targets.Count; i++)
            {
                Structure t = targets[i];

                seq.AppendCallback(() =>
                {
                    if (addEffect != null)
                    {
                        addEffect.Excute(t, caster);
                    }
                    else if (effect != null)
                    {
                        effect.Excute(t, caster);
                    }
                });

                if (i < targets.Count - 1)
                {
                    seq.AppendInterval(gap);
                }
            }
        });
    }

    public virtual void DoNothing(EffectSO effect, float addTime = 0f)
    {
        void DoNothing()
        {

        }
        if (effect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => DoNothing(), effect.time + addTime);
        }
    }

    public void Delay()
    {
        void DoNothing()
        {

        }
        if (effect != null)
        {
            if (effect.coolTime > 0)
            {
                ActionQueueManager.Instance.EnqueueVoidActionAfter(() => DoNothing(), effect.coolTime);
            }
        }
    }


    #endregion

    public void HealApplyTogether(LineCell cell, int input, Structure caster)
    {
        cell.GetStructure().HealSelf(ReturnNumber(input, cell.GetStructure(), caster));
    }

    public void DamageApplyTogether(LineCell cell, int input, Structure caster)
    {
        cell.GetStructure().GetDemageByCasterTogether(ReturnNumber(input, cell.GetStructure(), caster), caster);
    }

    public void BuffApply(LineCell cell, int input, Buff buff)
    {
        cell.GetStructure().GiveBuff(ReturnNumber(input), buff);
    }

    public void BuffApplyByTarget(LineCell cell, int input, Buff buff)
    {
        cell.GetStructure().GiveBuff(input, buff);
    }

    

    public virtual void ShieldApply(LineCell cell, int input, Structure caster)
    {
        cell.GetStructure().UpShield(ReturnNumber(input, cell.GetStructure(), caster));
    }


    public virtual void CellsActivate(EffectType Etype, int input, Action<LineCell, int, Structure> apply, Structure caster, LineCell target = null, Action < LineCell, Structure, bool> afterApply = null, bool isMelee = false)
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
                if (cell.IsActive())
                {
                    cells.Add(cell);
                    EffectActiveNoTime(cell.GetStructure(), caster);
                }
            }

            DoNothing(effect);

            foreach (LineCell cell in cells)
            {
                if (cell.IsActive())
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
                if (cell.IsActive())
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
                if (cell.IsActive())
                {
                    apply?.Invoke(cell, input, caster);
                }
            }
        }


        if (Etype == EffectType.AllAtOnce)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive())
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

    public void AfterHit(LineCell cell, Structure caster, bool isMelee = false)
    {
        cell.GetStructure().AfterHit(caster, isMelee);
    }


    public virtual void CellsActivate(EffectType Etype, int input, Buff buff, Action<LineCell, int, Buff> apply, Structure caster, LineCell target = null, EffectSO addEffect = null)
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
                    cells.Add(cell);
                    apply?.Invoke(cell, input, buff);
                }
            }
        }


        if (Etype == EffectType.OneByOne)
        {
            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive())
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
                if (cell.IsActive())
                {
                    cells.Add(cell);
                    EffectActiveNoTime(cell.GetStructure(), caster, addEffect);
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

        if (Etype == EffectType.OneByOneBySequence)
        {
            Sequence sequence = DOTween.Sequence();

            List<Structure> targets = new List<Structure>();

            float addTime = 0.1f;

            foreach (LineCell cell in TargetCells)
            {
                if (cell.IsActive())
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
                if (cell.IsActive())
                {
                    apply?.Invoke(cell, input, buff);
                }
            }
        }

    }

    



}







