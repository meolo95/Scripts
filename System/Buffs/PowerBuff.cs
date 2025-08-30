using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PowerBuff", menuName = "Buffs/PowerBuff")]
public class PowerBuff : Buffs
{
    //protected Structure caster;

    public override Buff buff
    {
        get { return thisBuff; }
    }

    public Pair<BuffActive, int>[] BSActive;
    public Pair<BuffActive, int>[] MTSActive;
    public Pair<BuffActive, int>[] MTEActive;
    public Pair<BuffActive, int>[] AActive;
    public Pair<BuffActive, int>[] CPActive;
    public Pair<BuffActive, int>[] CDActive;
    public Pair<BuffActive, int>[] HActive;
    public Pair<BuffActive, int>[] BEActive;
    public Pair<BuffActive, int>[] CEActive;
    public Pair<BuffActive, int>[] CAActive;
    public Pair<BuffActive, int>[] AMActive;
    public Pair<BuffActive, int>[] MActive;
    public Pair<BuffActive, int>[] KActive;
    public Pair<BuffActive, int>[] ADActive;
    public Pair<BuffActive, int>[] HRActive;
    public Pair<BuffActive, int>[] DActive;
    public Pair<BuffActive, int>[] MeActive;
    public Pair<BuffActive, int>[] MHActive;

    public Pair<BuffActive, int>[] ERTSActive;
    public Pair<BuffActive, int>[] ERTEActive;

    public Pair<BuffActive, int>[] DSActive;
    public Pair<BuffActive, int>[] HSActive;

    public override void SetUp(Structure caster)
    {
        this.caster = caster;


        //GlobalEventManager.Instance.BattleStart += BattleStart;

        //Debug.Log("SetUp");
        


        GlobalEventManager.Instance.BattleStart += BattleStart;
        GlobalEventManager.Instance.Attack += Attack;
        GlobalEventManager.Instance.Play += Play;
        GlobalEventManager.Instance.Draw += Draw;
        GlobalEventManager.Instance.BattleEnd += BattleEnd;
        GlobalEventManager.Instance.CardExtinct += CardExtinct;
        GlobalEventManager.Instance.Move += AnyoneMove;
        GlobalEventManager.Instance.CardAbandon += CardAbandon;
        GlobalEventManager.Instance.AnyoneDie += AnyoneDie;
        GlobalEventManager.Instance.HeroSkillUse += HeroSkillUse;

        caster.Hit += Hit;
        caster.HpReduce += HpReduce;
        caster.Move += CasterMove;

        caster.Kill += CasterKill;
        caster.Die += CasterDie;
        caster.Melee += CasterMelee;

        caster.MeleeHit += CasterMeleeHit;

        caster.AttackStructure += AttackStructure; 

        switch (caster.structureType)
        {
            case StructureType.Player:
                GlobalEventManager.Instance.MyTurnStart += CasterTurnStart;
                GlobalEventManager.Instance.MyTurnEnd += CasterTurnEnd;

                EnemyManager.Instance.row.TurnEnd += OpposeRowTurnEnd;
                EnemyManager.Instance.row.TurnStart += OpposeRowTurnStart;

                break;
            case StructureType.Enemy:
                GlobalEventManager.Instance.EnemyTurnStart += CasterTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd += CasterTurnEnd;


                PlayerManager.Instance.row.TurnEnd += OpposeRowTurnEnd;
                PlayerManager.Instance.row.TurnStart += OpposeRowTurnStart;

                break;
            case StructureType.Allies:
                GlobalEventManager.Instance.AlliesTurnStart += CasterTurnStart;
                GlobalEventManager.Instance.AlliesTurnEnd += CasterTurnEnd;


                EnemyManager.Instance.row.TurnEnd += OpposeRowTurnEnd;
                EnemyManager.Instance.row.TurnStart += OpposeRowTurnStart;

                break;
        }


    }
    
    public override void SetOff(Structure caster)
    {
        //Debug.Log("BuffSetOffed");

        GlobalEventManager.Instance.BattleStart -= BattleStart;
        GlobalEventManager.Instance.Attack -= Attack;
        GlobalEventManager.Instance.Play -= Play;
        GlobalEventManager.Instance.Draw -= Draw;
        GlobalEventManager.Instance.BattleEnd -= BattleEnd;
        GlobalEventManager.Instance.CardExtinct -= CardExtinct;
        GlobalEventManager.Instance.Move -= AnyoneMove;
        GlobalEventManager.Instance.CardAbandon -= CardAbandon;
        GlobalEventManager.Instance.AnyoneDie -= AnyoneDie;
        GlobalEventManager.Instance.HeroSkillUse -= HeroSkillUse;

        caster.Hit -= Hit;
        caster.HpReduce -= HpReduce;
        caster.Move -= CasterMove;

        caster.Kill -= CasterKill;
        caster.Die -= CasterDie;
        caster.Melee -= CasterMelee;

        caster.MeleeHit -= CasterMeleeHit;

        caster.AttackStructure -= AttackStructure;

        switch (caster.structureType)
        {
            case StructureType.Player:
                GlobalEventManager.Instance.MyTurnStart -= CasterTurnStart;
                GlobalEventManager.Instance.MyTurnEnd -= CasterTurnEnd;

                EnemyManager.Instance.row.TurnEnd -= OpposeRowTurnEnd;
                EnemyManager.Instance.row.TurnStart -= OpposeRowTurnStart;

                break;
            case StructureType.Enemy:
                GlobalEventManager.Instance.EnemyTurnStart -= CasterTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd -= CasterTurnEnd;

                PlayerManager.Instance.row.TurnEnd -= OpposeRowTurnEnd;
                PlayerManager.Instance.row.TurnStart -= OpposeRowTurnStart;
                break;
            case StructureType.Allies:
                GlobalEventManager.Instance.AlliesTurnStart -= CasterTurnStart;
                GlobalEventManager.Instance.AlliesTurnEnd -= CasterTurnEnd;

                EnemyManager.Instance.row.TurnEnd -= OpposeRowTurnEnd;
                EnemyManager.Instance.row.TurnStart -= OpposeRowTurnStart;
                break;
        }
    }
    public void ZeroCheck()
    {
        if (Number == 0)
        {
            SetOff(caster);
        }
    }


    

    public void NumberSetUp(int input)
    {
        if (caster.state == State.Live)
        {
            caster.SetBuffInput(input, buff);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
        }
    }
    public virtual void CasterTurnStart()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in MTSActive)
        {
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
        }
    }
    public virtual void CasterTurnEnd()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in MTEActive)
        {
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value, target, card))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, card.property))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, target))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            act.Key.Activate(ref temp, caster, act.Value, target, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value, property))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            act.Key.Activate(ref temp, caster, act.Value, property, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value, property))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            act.Key.Activate(ref temp, caster, act.Value, property, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, target))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, target, thisBuff);
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, start, end))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, start, end))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, mover))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            act.Key.Activate(ref temp, caster, act.Value, mover, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, target))
            {
                break;
            }

            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
        }
    }

    public virtual void CasterDie(Structure killer)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in DActive)
        {
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, killer))
            {
                break;
            }

            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            act.Key.Activate(ref temp, caster, act.Value, killer, thisBuff);
            NumberSetUp(temp);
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
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }

            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
        }
    }

    public virtual void CasterMeleeHit(Structure attacker)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in MHActive)
        {
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, attacker))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, attacker, thisBuff);
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
        }
    }

    public virtual void OpposeRowTurnStart()
    {

        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in ERTSActive)
        {
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
        }
    }

    public virtual void OpposeRowTurnEnd()
    {

        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in ERTEActive)
        {
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
        }
    }

    public virtual void AttackStructure(Structure target)
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in DSActive)
        {
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            if (!act.Key.If(ref temp, caster, act.Value, target))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            act.Key.Activate(ref temp, caster, act.Value, target, thisBuff);
            NumberSetUp(temp);
        }
    }


    public virtual void HeroSkillUse()
    {
        if (caster.state == State.Die)
        {
            return;
        }

        foreach (var act in HSActive)
        {
            int temp = Number;
            if (!act.Key.If(ref temp, caster, act.Value))
            {
                break;
            }
            act.Key.Activate(ref temp, caster, act.Value, thisBuff);
            NumberSetUp(temp);
        }
    }
}
