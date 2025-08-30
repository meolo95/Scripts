using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "CasterFrontCellsBuff", menuName = "AbActive/CasterFrontCellsBuff")]
public class CasterFrontCellsBuff : GiveBuff
{
    public EffectType eType;
    public int length;

    public override void Activate(int num, Structure caster)
    {
        if (eType == EffectType.AllAtOnce)
        {
            EffectActive(caster, caster);
        }
        CellsActivate(eType, num, buff, BuffApply, caster);

    }

    public override List<LineCell> Targets(Structure caster)
    {
        return caster.cell.row.OpposeRow.CasterFrontAllRows(caster.cell, length);
    }
}
