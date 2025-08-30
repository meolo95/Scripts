using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingShieldf", menuName = "AbActive/Cleaving/CleavingShield")]
public class CleavingShield : GiveShield
{
    public EffectType eType;
    public bool IsToAllies;

    public override void Activate(int num, Structure caster)
    {
        if (eType == EffectType.AllAtOnce)
        {
            if (caster.isEnemy)
            {
                EffectActive(PlayerManager.Instance.middle, caster);
            }
            else
            {
                EffectActive(EnemyManager.Instance.middle, caster);
            }
        }

        ShieldEffectNoTime(caster);

        CellsActivate(eType, num, ShieldApply, caster);

    }

    public override List<LineCell> Targets(Structure caster)
    {
        List<LineCell> cells;

        if (IsToAllies)
        {
            cells = caster.cell.row.AllCells;
        }
        else
        {
            cells = caster.cell.row.OpposeRow.AllCells;
        }

        return cells;
    }


    public virtual void ShieldEffectNoTime(Structure caster)
    {
        foreach (LineCell cell in Targets(caster))
        {
            if (cell.IsActive())
            {
                EffectActiveNoTime(cell.GetStructure(), caster, shieldEffect);
            }
        }
        DoNothing(shieldEffect);
    }
}
