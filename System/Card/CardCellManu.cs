using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardCellManu
{
    //public Property property;

    //PairSet[] sets;
    //Pair<AbActive, int> targetActive;



    public void CellChoice(EnemyActives card, LineCell target)
    {

    }

    public void CellChoice(PropertyGetter card, LineCell target)
    {
        Predict(card, target);
        if (card.property.targetActive != -1)
        {
            if (target != null)
            {
                if (card.targetActive.Key.Targets(target, card.targetActive.Key.activeTargets, card.caster) != null)
                {
                    foreach (var cell in card.targetActive.Key.Targets(target, card.targetActive.Key.activeTargets, card.caster))
                    {
                        cell.Choosen(card.caster);
                        if (cell.isActive)
                        {
                            //Predict(cell.GetStructure(), PlayerManager.Instance.pStructure);
                        }
                    }
                }
            }
        }
    }


    
    public void CellOff(PropertyGetter card, LineCell target)
    {
        if (card.property.targetActive != -1)
        {
            if (target != null)
            {
                if (card.targetActive.Key.Targets(target, card.targetActive.Key.activeTargets, card.caster) != null)
                {
                    foreach (var cell in card.targetActive.Key.Targets(target, card.targetActive.Key.activeTargets, card.caster))
                    {
                        cell.Out();
                        if (cell.isActive)
                        {
                            cell.GetStructure().PredicUIBack();
                        }
                    }
                }
            }
        }
    }

    public bool isOut;

    public void SpellCellChoice(CardStructure card)
    {
        if (card.property.targetActive != -1)
        {
            if (card.targetActive.Key.Targets(card.caster) != null)
            {
                if (!isOut)
                {
                    Predict(card);
                    if (card.property.targetActive != -1)
                    {
                        foreach (var cell in card.targetActive.Key.Targets(card.caster))
                        {
                            cell.Choosen(card.caster);
                        }
                    }
                }
                isOut = true;
            }
        }

    }
    public void SpellCellOut(CardStructure card)
    {
        if (card.property.targetActive != -1)
        {
            if (card.targetActive.Key.Targets(card.caster) != null)
            {
                isOut = false;
                if (card.property.targetActive != -1)
                {
                    foreach (var cell in card.targetActive.Key.Targets(card.caster))
                    {
                        cell.Out();
                        if (cell.isActive)
                        {
                            cell.GetStructure().PredicUIBack();
                        }
                    }
                }
            }
            else
            {

            }
        }
    }

    public void RangeCellChoice(CardStructure card)
    {
        if (card.isRanged)
        {
            foreach (var cell in card.range.Targets(card.caster))
            {
                cell.ChoosenRange(card.caster);
            }
        }
        
    }

    public void RangeCellChoice(PropertyGetter card)
    {
        if (card.isRanged)
        {
            foreach (var cell in card.range.Targets(card.caster))
            {
                cell.ChoosenRange(card.caster);
            }
        }

    }

    public void RangeCellOut(CardStructure card)
    {
        //if (IsLimittedByRange(Limit) != null)
        //{
        //}

        if (card.isRanged)
        {
            foreach (var cell in card.range.Targets(card.caster))
            {
                //cell.Out();
            }
            foreach (var cell in PlayerManager.Instance.row.AllCells)
            {
                cell.Out();
            }
            foreach (var cell in PlayerManager.Instance.row.OpposeRow.AllCells)
            {
                cell.Out();
            }
        }

    }
    public void RangeCellOut(PropertyGetter card)
    {
        //if (IsLimittedByRange(Limit) != null)
        //{
        //}

        if (card.isRanged)
        {
            foreach (var cell in card.range.Targets(card.caster))
            {
                //cell.Out();
            }
            foreach (var cell in card.caster.cell.row.AllCells)
            {
                cell.Out();
            }
            foreach (var cell in card.caster.cell.row.OpposeRow.AllCells)
            {
                cell.Out();
            }
        }

    }




    public void Predict(PropertyGetter card, LineCell target)
    {

        foreach (var active in card.sets[card.enforce].pairSet)
        {
            if (!active.Key.Predict(active.Value, target, card.caster))
            {
                break;
            }
            if (!active.Key.Predict(active.Value, card.caster))
            {
                break;
            }
            if (!active.Key.Predict(active.Value, target))
            {
                break;
            }
        }
    }

    public void Predict(PropertyGetter card)
    {

        foreach (var active in card.sets[card.enforce].pairSet)
        {
            if (!active.Key.Predict(active.Value, card.caster))
            {
                break;
            }

        }

    }



    #region cardCondition
    public IfInRange IsLimittedByRange(CardLimit[] Limit)
    {
        foreach (var limit in Limit)
        {
            if (limit is IfInRange range)
            {
                return range;
            }
        }
        return null;
    }


    public bool IsPossible(PropertyGetter card)
    {
        if (card.Limit != null && card.Limit.Length != 0)
        {
            foreach (var limit in card.Limit)
            {
                if (!limit.IsPossible(CardManager.Instance.OnCell, card.caster))
                {
                    return false;
                }
            }
            return true;
        }
        else
        {
            return true;
        }
    }
    public bool IsPossible(PropertyGetter card, LineCell onCell)
    {
        if (card.Limit != null)
        {
            if ((card.Limit.Length != 0))
            {
                foreach (var limit in card.Limit)
                {
                    if (!limit.IsPossible(onCell, card.caster))
                    {
                        return false;
                    }
                }
                return true;

            }
            return true;

        }
        else
        {
            return true;
        }


    }

    public bool IsPossibleClick(CardStructure card)
    {
        if (card.ClickLimit != null)
        {
            if (card.ClickLimit.IsPossible(CardManager.Instance.OnCell, card.caster))
            {
                return true;
            }
            return false;
        }
        else
        {
            return true;
        }
    }

    #endregion
}
