using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Scar", menuName = "Power/Scar")]
public class Scar : Power
{
    public override Buff buff
    {
        get { return Buff.Scar; }
    }

    public override void Hit(Structure Attacker)
    {
        HighLightBuff();
        EffectActive(caster, caster);
        caster.HpDemage(Number);
    }


}
