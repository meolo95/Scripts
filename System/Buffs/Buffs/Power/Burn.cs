using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[System.Serializable]
[CreateAssetMenu(fileName = "Burn", menuName = "BuffSO/Burn")]
public class Burn : PowerBuff
{
    public override Buff buff
    {
        get { return Buff.Burn; }
    }

    public override void CasterTurnEnd()
    {
        if (Number > 0)
        {
            HighLightBuff();
            EffectActive(effect, caster, caster);
            if (caster.BuffManager.buffs.ContainsKey(Buff.FireImmunity))
            {
                if (caster.BuffManager.buffs[Buff.FireImmunity].Number == 0)
                {
                    caster.HpDemage(Number);
                    if (RelicsManager.Instance.IsEquiped(146))
                    {
                        EffectActive(effect, caster, caster);
                        caster.HpDemage(Number);
                    }
                }
            }
            else
            {
                caster.HpDemage(Number);
                if (RelicsManager.Instance.IsEquiped(146))
                {
                    if (caster.structureType == StructureType.Enemy)
                    {
                        EffectActive(effect, caster, caster);
                        caster.HpDemage(Number);
                    }
                }
            }
        }
    }



}