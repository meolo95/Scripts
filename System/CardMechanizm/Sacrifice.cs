using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[System.Serializable]
[CreateAssetMenu(fileName = "Sacrifice", menuName = "AbActive/Sacrifice")]
public class Sacrifice : AbActive
{
    public override void Activate(int num, Structure caster)
    {
        EffectActive(caster, caster);
        caster.HpDemage(num);
    }
}
