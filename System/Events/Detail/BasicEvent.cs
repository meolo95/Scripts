using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public abstract class BasicEvent : ScriptableObject
{
    public int number;
    public AbActive active;


    public virtual bool Activate()
    {
        return true;
    }
    public virtual bool Activate(int input)
    {
        return true;
    }

    public virtual bool Activate(int input, Structure caster)
    {
        return true;
    }

    public virtual bool If()
    {
        return true;
    }

    public virtual bool If(int input)
    {
        return true;
    }

    public virtual bool If(int input, Structure caster)
    {
        return true;
    }

    public virtual string Setup(int input)
    {
        return null;
    }

    public virtual Property ReturnCard()
    {
        return null;
    }
    public virtual Relics ReturnRelic()
    {
        return null;
    }
    public virtual EnemyProperty ReturnEnemy()
    {
        return null;
    }

    public virtual TooltipContent ReturnTooltip()
    {
        return null;
    }
}
