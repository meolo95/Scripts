using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardLimit : ScriptableObject
{
    public int Number;
    public virtual bool IsPossible( LineCell target, Structure caster)
    {
        return true;
    }
}
