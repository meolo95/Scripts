using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[System.Serializable]
[CreateAssetMenu(fileName = "Corruption", menuName = "BuffSO/Corruption")]
public class Corruption : Power
{

    public override Buff buff
    {
        get { return Buff.Corruption; }
    }

    public override void CasterTurnStart()
    {
        if (Number > 0)
        {
            HighLightBuff();
            EffectActive(caster, caster);
            caster.HpDemage(Number);

        }
    }


}