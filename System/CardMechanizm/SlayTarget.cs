using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "SlayTarget", menuName = "AbActive/SlayTarget")]
public class SlayTarget : AbActive
{
    public override void Activate(int num, LineCell target, Structure caster)
    {
        if (target != null)
        {
        }

        EffectActive(target.GetStructure(), caster);
        target.GetStructure().Slay(caster);

    }
}
