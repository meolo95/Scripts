using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetMana", menuName = "AbActive/GetMana")]
public class GetMana : AbActive
{
    public EffectSO addEffect;
    public bool isMinus;

    public override void Activate(int num, Structure caster)
    {
        if (isMinus)
        {
            num *= -1;
        }

        if (num >= 0)
        {
            EffectActive(caster, caster);
        }
        else
        {
            EffectActive(caster, caster, addEffect);
        }

        

        PlayerManager.Instance.PlayerMpManu(num);
    }
}