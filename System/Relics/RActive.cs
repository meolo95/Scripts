using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu (fileName = "RActive", menuName = "Relics/RActive")]
public class RActive : ScriptableObject
{
    public AbActive active;



    public void HighlightRelic(Structure caster, Sprite sprite)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play("Buff"));
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() =>
        VFXObjectPool.Instance.VFXPull("BuffSprite", caster, caster, 0, 0.5f, caster.BuffManager.BuffSprite.Impact, sprite), 0.05f
        );
    }

    public virtual void Activate(ref int stack, Structure caster, int stackLimit, int input, Sprite sprite)
    {
    }

    public virtual void Activate(ref int stack, Structure caster, int stackLimit, int input, Structure target, CardStructure card, Sprite sprite)
    {

    }

    public virtual void Activate(ref int stack, Structure caster, int stackLimit, int input, Property property, Sprite sprite)
    {

    }

    public virtual void Activate(ref int stack, Structure caster, int stackLimit, int input, Structure target, Sprite sprite)
    {

    }

    public virtual bool If(ref int stack, Structure caster, int stackLimit, int input, Structure target, CardStructure card)
    {
        return true;
    }
    public virtual bool If(ref int stack, Structure caster, int stackLimit, int input, Structure target)
    {
        return true;
    }
    public virtual bool If(ref int stack, Structure caster, int stackLimit, int input)
    {
        return true;
    }
    public virtual bool If(ref int stack, Structure caster, int stackLimit, int input, Property property)
    {
        return true;
    }
    public virtual bool If(ref int stack, Structure caster, int stackLimit, int input, LineCell before, LineCell after)
    {
        return true;
    }

}
