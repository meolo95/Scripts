using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "BlessingOfCorruption", menuName = "BuffSO/BlessingOfCorruption")]
public class BlessingOfCorruption : Buffs
{
    public override Buff buff
    {
        get { return Buff.BlessingOfCorruption; }
    }
}
