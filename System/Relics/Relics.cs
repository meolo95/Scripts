using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[System.Serializable]
public abstract class Relics : TarkovData
{
    public int Tier = 1;

    public string Name { get { return $"Relic-{relicNumber:D3}-Name"; } }
    public string Description { get { return $"Relic-{relicNumber:D3}-Description"; } }


    protected EnemyStructure enemy;
    //protected Structure player;
    protected Structure caster;
    public int relicNumber;
    public Sprite sprite;

    public int money;
    public bool isEvent;
    public Sprite tierGem;

    public int addVolume;

    public int GetAddVolume
    {
        get
        {
            if (relicNumber == 153)
            {
                return stack;
            }
            return addVolume;
        }
    }

    public bool isSign;

    public bool isDublicable;
    public bool isPackable = true;
    public int unLock = 1;

    public bool isImprintable;

    public RelicUIDescription RUDescription;


    public Triple<RActive, int, int>[] GetActive;

    public Triple<RActive, int, int>[] BSActive;
    public Triple<RActive, int, int>[] MTSActive;
    public Triple<RActive, int, int>[] MTEActive;
    public Triple<RActive, int, int>[] ETSActive;
    public Triple<RActive, int, int>[] ETEActive;
    public Triple<RActive, int, int>[] AActive;
    public Triple<RActive, int, int>[] CPActive;
    public Triple<RActive, int, int>[] CDActive;
    public Triple<RActive, int, int>[] HActive;
    public Triple<RActive, int, int>[] BEActive;
    public Triple<RActive, int, int>[] CEActive;
    public Triple<RActive, int, int>[] CAActive;
    public Triple<RActive, int, int>[] AMActive;
    public Triple<RActive, int, int>[] MActive;
    public Triple<RActive, int, int>[] KActive;
    public Triple<RActive, int, int>[] ADActive;
    public Triple<RActive, int, int>[] HRActive;
    public Triple<RActive, int, int>[] CCActive;
    public Triple<RActive, int, int>[] AKActive;
    public Triple<RActive, int, int>[] AHActive;
    public Triple<RActive, int, int>[] AHdActive;
    public Triple<RActive, int, int>[] HUActive;
    public Triple<RActive, int, int>[] MeActive;

    private int _stack;
    public int stack
    {
        get { return _stack; }
        set
        {
            _stack = value;
            RelicsManager.Instance.Uiup();
        }
    }


    public void OnValidate()
    {
#if UNITY_EDITOR
        //EditorUtility.SetDirty(this);
#endif
    }

    public List<TooltipContent> tooltip()
    {
        List<TooltipContent> tempList = new List<TooltipContent>();
        TooltipContent temp = new TooltipContent();
        temp.header = LocalizationManager.GetLocalizedText(Name);
        temp.content = RUDescription.FormatDescription(this);
        temp.frontImage = sprite;
        tempList.Add(temp);
        return tempList;
    }
    public string GetDescription()
    {
        return RUDescription.FormatRemovedBrackets(this);
    }
    public string GetTooltipDescription()
    {
        return RUDescription.FormatDescription(this);
    }

    public void BasicSetup(Structure player, int stack = 0)
    {
        //this.player = player;
        this.caster = player;

        this.stack = stack;
    }

    public void SetUp(Structure player)
    {
        //this.player = player;
        this.caster = player;

        GlobalEventManager.Instance.BattleStart += BattleStart;
        //GlobalEventManager.Instance.Hit += Hit;
        caster.Hit += Hit;
        caster.HpReduce += HpReduce;
        caster.Move += CasterMove;
        caster.Kill += CasterKill;
        caster.Melee += CasterMelee;
        GlobalEventManager.Instance.Attack += Attack;
        GlobalEventManager.Instance.Play += Play;
        GlobalEventManager.Instance.Draw += Draw;



        switch (caster.structureType)
        {
            case StructureType.Player:
                GlobalEventManager.Instance.MyTurnStart += MyTurnStart;
                GlobalEventManager.Instance.MyTurnEnd += MyTurnEnd;

                GlobalEventManager.Instance.EnemyTurnStart += EnemyTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd += EnemyTurnEnd;

                break;
            case StructureType.Enemy:
                GlobalEventManager.Instance.EnemyTurnStart += MyTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd += MyTurnEnd;

                PlayerManager.Instance.row.TurnEnd += EnemyTurnStart;
                PlayerManager.Instance.row.TurnStart += EnemyTurnEnd;
                break;
            case StructureType.Allies:
                GlobalEventManager.Instance.AlliesTurnStart += MyTurnStart;
                GlobalEventManager.Instance.AlliesTurnEnd += MyTurnEnd;

                GlobalEventManager.Instance.EnemyTurnStart += EnemyTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd += EnemyTurnEnd;
                break;
        }




        GlobalEventManager.Instance.Move += AnyoneMove;
        GlobalEventManager.Instance.CardExtinct += CardExtinct;
        GlobalEventManager.Instance.CardAbandon += CardAbandon;
        GlobalEventManager.Instance.BattleEnd += BattleEnd;
        GlobalEventManager.Instance.AnyoneDie += AnyoneDie;
        GlobalEventManager.Instance.CardCreate += CardCreate;
        GlobalEventManager.Instance.AnyoneKill += AnyoneKill;
        GlobalEventManager.Instance.AnyoneHit += AnyoneHit;
        GlobalEventManager.Instance.AnyoneHit += AnyoneHited;
        GlobalEventManager.Instance.HeroSkillUse += HeroSkillUse; 
    }

    public void SetOff()
    {
        GlobalEventManager.Instance.BattleStart -= BattleStart;
        //GlobalEventManager.Instance.Hit += Hit;
        caster.Hit -= Hit;
        caster.HpReduce -= HpReduce;
        caster.Move -= CasterMove;
        caster.Kill -= CasterKill;
        caster.Melee -= CasterMelee;
        GlobalEventManager.Instance.Attack -= Attack;
        GlobalEventManager.Instance.Play -= Play;
        GlobalEventManager.Instance.Draw -= Draw;




        switch (caster.structureType)
        {
            case StructureType.Player:
                GlobalEventManager.Instance.MyTurnStart -= MyTurnStart;
                GlobalEventManager.Instance.MyTurnEnd -= MyTurnEnd;

                GlobalEventManager.Instance.EnemyTurnStart -= EnemyTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd -= EnemyTurnEnd;

                break;
            case StructureType.Enemy:
                GlobalEventManager.Instance.EnemyTurnStart -= MyTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd -= MyTurnEnd;

                PlayerManager.Instance.row.TurnEnd -= EnemyTurnStart;
                PlayerManager.Instance.row.TurnStart -= EnemyTurnEnd;
                break;
            case StructureType.Allies:
                GlobalEventManager.Instance.AlliesTurnStart -= MyTurnStart;
                GlobalEventManager.Instance.AlliesTurnEnd -= MyTurnEnd;

                GlobalEventManager.Instance.EnemyTurnStart -= EnemyTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd -= EnemyTurnEnd;
                break;
        }


        GlobalEventManager.Instance.Move -= AnyoneMove;
        GlobalEventManager.Instance.CardExtinct -= CardExtinct;
        GlobalEventManager.Instance.CardAbandon -= CardAbandon;
        GlobalEventManager.Instance.BattleEnd -= BattleEnd;
        GlobalEventManager.Instance.AnyoneDie -= AnyoneDie;
        GlobalEventManager.Instance.CardCreate -= CardCreate;
        GlobalEventManager.Instance.AnyoneKill -= AnyoneKill;
        GlobalEventManager.Instance.AnyoneHit -= AnyoneHit;
        GlobalEventManager.Instance.AnyoneHit -= AnyoneHited;
        GlobalEventManager.Instance.HeroSkillUse -= HeroSkillUse;
    }


    public virtual void Get()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in GetActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void BattleStart()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in BSActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void MyTurnStart()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in MTSActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void MyTurnEnd()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in MTEActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void EnemyTurnStart()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in ETSActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void EnemyTurnEnd()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in ETEActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void Attack(Structure target, CardStructure card)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in AActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, target, card))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, card.property))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, target))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);

            if (target.cell != null)
            {
                Debug.Log($"cellIndex : {target.cell.cellIndex.Item1}, {target.cell.cellIndex.Item2}");
            }

            act.Key.Activate(ref temp, caster, act.Value, act.Third, target, sprite);
            stack = temp;
        }
    }
    public virtual void Play(Property property)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in CPActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, property))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            act.Key.Activate(ref temp, caster, act.Value, act.Third, property, sprite);
            stack = temp;
        }
    }
    public virtual void Draw(Property property)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in CDActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, property))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            act.Key.Activate(ref temp, caster, act.Value, act.Third, property, sprite);
            stack = temp;
        }
    }
    public virtual void Hit(Structure target)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in HActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, target))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, target, sprite);
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void HpReduce(Structure killer)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in HRActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void CasterMove(LineCell start, LineCell end)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in MActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, start, end))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void AnyoneMove(LineCell start, LineCell end, Structure mover)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in AMActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, start, end))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, mover))
            {
                break;
            }

            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            act.Key.Activate(ref temp, caster, act.Value, act.Third, mover, sprite);
            stack = temp;
        }
    }
    public virtual void CasterKill(Structure target)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in KActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }

            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }

    public virtual void BattleEnd()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in BEActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }

    public virtual void CardExtinct()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in CEActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void CardAbandon(Property card)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in CAActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
    public virtual void AnyoneDie(Structure target)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in ADActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, target))
            {
                break;
            }

            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }

    public virtual void CardCreate(Property card)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in CCActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third, card))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            act.Key.Activate(ref temp, caster, act.Value, act.Third, card, sprite);
            stack = temp;
        }
    }


    public virtual void AnyoneKill(Structure target, Structure killer)
    {
        if (killer.state == State.Die)
        {
            return;
        }

        foreach (var act in AKActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, killer, act.Value, act.Third))
            {
                break;
            }
            if (!act.Key.If(ref temp, killer, act.Value, act.Third, target))
            {
                break;
            }

            act.Key.Activate(ref temp, killer, act.Value, act.Third, sprite);
            act.Key.Activate(ref temp, killer, act.Value, act.Third, target, sprite);
            stack = temp;
        }
    }

    public virtual void AnyoneHit(Structure target, Structure Hitter)
    {
        if (Hitter.state == State.Die)
        {
            return;
        }

        foreach (var act in AHActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, Hitter, act.Value, act.Third))
            {
                break;
            }
            if (!act.Key.If(ref temp, Hitter, act.Value, act.Third, target))
            {
                break;
            }

            act.Key.Activate(ref temp, target, act.Value, act.Third, sprite);
            act.Key.Activate(ref temp, Hitter, act.Value, act.Third, target, sprite);
            stack = temp;
        }
    }

    public virtual void AnyoneHited(Structure target, Structure Hitter)
    {
        if (target.state == State.Die)
        {
            return;
        }

        foreach (var act in AHdActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, target, act.Value, act.Third))
            {
                break;
            }
            if (!act.Key.If(ref temp, target, act.Value, act.Third, Hitter))
            {
                break;
            }

            act.Key.Activate(ref temp, target, act.Value, act.Third, sprite);
            act.Key.Activate(ref temp, target, act.Value, act.Third, Hitter, sprite);
            stack = temp;
        }
    }

    public virtual void HeroSkillUse()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in HUActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }

    public virtual void CasterMelee()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in MeActive)
        {
            int temp = stack;
            if (!act.Key.If(ref temp, caster, act.Value, act.Third))
            {
                break;
            }

            act.Key.Activate(ref temp, caster, act.Value, act.Third, sprite);
            stack = temp;
        }
    }
}



