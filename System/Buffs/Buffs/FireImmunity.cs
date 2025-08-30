using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "FireImmunity", menuName = "BuffSO/FireImmunity")]
public class FireImmunity : Buffs
{
    public override Buff buff
    {
        get { return Buff.FireImmunity; }
    }
}
