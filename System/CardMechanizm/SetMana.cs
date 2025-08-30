using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "SetMana", menuName = "AbActive/SetMana")]
public class SetMana : AbActive
{

    public override void Activate(int num, Structure caster)
    {
        EffectActive(caster, caster);
        PlayerManager.Instance.PlayerMpManu(-PlayerManager.Instance.pStructure.Mana);
    }
}