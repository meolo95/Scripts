using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingHeal", menuName = "AbActive/Heal/CleavingHeal")]
public class CleavingHeal : Heal
{
    public EffectType eType;
    public bool IsToAllies;


    public override void Activate(int num, LineCell target, Structure caster)
    {
    }


    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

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

    public List<LineCell> AbCells = new List<LineCell>();

    public override List<LineCell> Targets(Structure caster)
    {
        AbCells.Clear();
        if (IsToAllies)
        {
            AbCells.AddRange(caster.cell.row.AllCells);
            for (int i = AbCells.Count - 1; i >= 0; i--)
            {
                if (AbCells[i].GetStructure() == caster)
                {
                    AbCells.RemoveAt(i);
                }
            }
        }
        else
        {
            AbCells.AddRange(caster.cell.row.OpposeRow.AllCells);
        }

        return AbCells;
    }

}
