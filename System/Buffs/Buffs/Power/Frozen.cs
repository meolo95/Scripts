using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Frozen", menuName = "Power/Frozen")]
public class Frozen : Power
{

    public override Buff buff
    {
        get { return Buff.Frozen; }
    }

    public override void Move(LineCell start, LineCell end)
    {
        HighLightBuff();
    }
}
