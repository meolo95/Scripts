using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropertyGetter : MonoBehaviour
{
    public Property property;

    public Type type;

    public bool isExtinction;

    public Structure caster;

    public int enforce;

    public PairSet[] sets;

    public Activator activator = new Activator();


    public CardTarget ctarget;

    public bool isRanged;

    public IfInRange range;
    public CardLimit[] Limit;
    public CardLimit ClickLimit;


    public Pair<AbActive, int> targetActive;

    public bool DrawActive;
    public CombatType combat;


    public virtual void SetUp(Property property, bool isQueueable = true)
    {
        caster = PlayerManager.Instance.pStructure;
        this.property = property;
        DrawActive = property.DrawActive;

        enforce = property.enforce;


        ctarget = property.CardTarget;
        type = property.Type;
        isExtinction = property.IsExtiction;
        sets = property.pairs;

        isRanged = property.isRanged;
        SetLimit();


        ClickLimit = property.ClickLimit;
        combat = property.combat;



        GetTargetingActive();
    }


    public void SetLimit()
    {
        if (property.enforce == 0)
        {
            range = property.range;
            Limit = property.Limit;
            return;
        }

        if (property.isAddLimitation)
        {
            range = property.additionalLimitSet[0].range;
            Limit = property.additionalLimitSet[0].Limit;
        }
        else
        {
            range = property.range;
            Limit = property.Limit;
        }
    }


    public void GetTargetingActive()
    {
        if (property.targetActive != -1)
        {
            if (sets[enforce].pairSet.Length > property.targetActive)
            {
                targetActive = sets[enforce].pairSet[property.targetActive];
            }
        }
    }

    public LineCell MeleeTargeting()
    {
        LineCell temp = null;
        foreach (var targetCell in targetActive.Key.Targets(caster))
        {
            if (targetCell.IsActive())
            {
                temp = targetCell;
                break;
            }
        }
        return temp;
    }

    public void Active(LineCell target, Structure caster)
    {
        activator.Active(sets[enforce].pairSet, target, caster, combat, type);
        EnemyManager.Instance.IfBattleEnd();
    }
}
