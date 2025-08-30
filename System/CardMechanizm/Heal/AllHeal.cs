using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "AllHeal", menuName = "AbActive/Heal/AllHeal")]
public class AllHeal : Heal
{
    public EffectType eType;

    public override void Activate(int num, LineCell target, Structure caster)
    {
    }


    public override void Activate(int num, Structure caster)
    {
        if (!CorruptionCheck(caster))
        {
            if (eType == EffectType.AllAtOnce)
            {
                EffectActive(caster, caster);
            }
            CellsActivate(eType, num, HealApplyTogether, caster, null);
        }
        else
        {
            if (eType == EffectType.AllAtOnce)
            {
                CorruptionEffectActive(caster, caster);
            }

            CellsActivate(eType, num, Buff.Corruption, BuffApply, caster, null, CorruptionEffect);
        }

        
    }

    List<LineCell> AbCells = new List<LineCell>();

    public override List<LineCell> Targets(Structure caster)
    {
        AbCells.Clear();
        AbCells.AddRange(caster.cell.row.AllCells);
        AbCells.AddRange(caster.cell.row.OpposeRow.AllCells);
        for (int i = AbCells.Count - 1; i >= 0; i--)
        {
            if (AbCells[i].GetStructure() == caster)
            {
                //AbCells.RemoveAt(i);
            }
        }
        return AbCells;
    }


}
