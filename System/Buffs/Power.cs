using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Power : Buffs
{
    protected Structure caster;


    public override void SetUp(Structure caster)
    {
        this.caster = caster;


        //GlobalEventManager.Instance.BattleStart += BattleStart;

        GlobalEventManager.Instance.Attack += Attack;
        GlobalEventManager.Instance.Play += Play;
        GlobalEventManager.Instance.Draw += Draw;
        GlobalEventManager.Instance.BattleEnd += BattleEnd;
        GlobalEventManager.Instance.CardExtinct += CardExtinct;

        caster.Hit += Hit;
        caster.HpReduce += HpReduce;
        caster.Move += Move;

        switch (caster.structureType)
        {
            case StructureType.Player:
                GlobalEventManager.Instance.MyTurnStart += CasterTurnStart;
                GlobalEventManager.Instance.MyTurnEnd += CasterTurnEnd;
                break;
            case StructureType.Enemy:
                GlobalEventManager.Instance.EnemyTurnStart += CasterTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd += CasterTurnEnd;
                break;
            case StructureType.Allies:
                GlobalEventManager.Instance.AlliesTurnStart += CasterTurnStart;
                GlobalEventManager.Instance.AlliesTurnEnd += CasterTurnEnd;
                break;
        }


    }
    
    public override void SetOff(Structure caster)
    {
        GlobalEventManager.Instance.Attack -= Attack;
        GlobalEventManager.Instance.Play -= Play;
        GlobalEventManager.Instance.Draw -= Draw;
        GlobalEventManager.Instance.BattleEnd -= BattleEnd;
        GlobalEventManager.Instance.CardExtinct -= CardExtinct;

        caster.Hit -= Hit;
        caster.HpReduce -= HpReduce;
        caster.Move -= Move;

        switch (caster.structureType)
        {
            case StructureType.Player:
                GlobalEventManager.Instance.MyTurnStart -= CasterTurnStart;
                GlobalEventManager.Instance.MyTurnEnd -= CasterTurnEnd;
                break;
            case StructureType.Enemy:
                GlobalEventManager.Instance.EnemyTurnStart -= CasterTurnStart;
                GlobalEventManager.Instance.EnemyTurnEnd -= CasterTurnEnd;
                break;
            case StructureType.Allies:
                GlobalEventManager.Instance.AlliesTurnStart -= CasterTurnStart;
                GlobalEventManager.Instance.AlliesTurnEnd -= CasterTurnEnd;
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

    public virtual void EffectActive(Structure target, Structure caster)
    {
        if (effect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => effect.Excute(target, caster), effect.Time);
        }
    }

    public void HighLightBuff()
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => caster.BuffManager.buffUIManager.HighlightBuff(buff));
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() =>
        VFXObjectPool.Instance.VFXPull(caster.BuffManager.BuffSprite.name, caster, caster, 0, 0.5f, caster.BuffManager.BuffSprite.Impact, buff), 0.1f
        );
    }


    public virtual void BattleStart()
    {

    }
    public virtual void CasterTurnStart()
    {

    }
    public virtual void CasterTurnEnd()
    {

    }
    public virtual void Attack(Structure target, CardStructure card)
    {

    }
    public virtual void Play(Property property)
    {

    }
    public virtual void Draw(Property property)
    {

    }
    public virtual void Hit(Structure Attacker)
    {

    }
    public virtual void HpReduce(Structure killer)
    {

    }
    public virtual void Move(LineCell start, LineCell end)
    {

    }

    public virtual void BattleEnd()
    {

    }

    public virtual void CardExtinct()
    {

    }

}
