using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "BuffActive", menuName = "Buffs/BuffActive")]
public class BuffActive : ScriptableObject
{
    public AbActive active;



    public void HighlightBuff(Structure caster, Buff buff)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => caster.BuffManager.buffUIManager.HighlightBuff(buff));
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() =>
        VFXObjectPool.Instance.VFXPull(caster.BuffManager.BuffSprite.name, caster, caster, 0, 0.5f, caster.BuffManager.BuffSprite.Impact, buff), 0.1f
        );
    }

    public virtual void Activate(ref int stack, Structure caster, int input, Buff buff)
    {
    }

    public virtual void Activate(ref int stack, Structure caster, int input, Structure target, CardStructure card, Buff buff)
    {

    }

    public virtual void Activate(ref int stack, Structure caster, int input, Property property, Buff buff)
    {

    }

    public virtual void Activate(ref int stack, Structure caster, int input, Structure target, Buff buff)
    {

    }

    public virtual bool If(ref int stack, Structure caster, int input, Structure target, CardStructure card)
    {
        return true;
    }
    public virtual bool If(ref int stack, Structure caster, int input, Structure target)
    {
        return true;
    }
    public virtual bool If(ref int stack, Structure caster, int input)
    {
        return true;
    }
    public virtual bool If(ref int stack, Structure caster, int input, Property property)
    {
        return true;
    }
    public virtual bool If(ref int stack, Structure caster, int input, LineCell before, LineCell after)
    {
        return true;
    }
}
