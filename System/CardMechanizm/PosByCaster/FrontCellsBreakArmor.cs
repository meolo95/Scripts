using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "FrontCellsBreakArmor", menuName = "AbActive/FrontCellsBreakArmor")]
public class FrontCellsBreakArmor : AbActive
{
    public EffectType Etype;
    public int length;
    public bool IsFromCaster;

    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

        if (!IsFromCaster)
        {
            if (Etype == EffectType.AllAtOnce)
            {
                EffectActive(caster.cell.row.OpposeRow.FrontPos(caster.cell), caster.isEnemy);
            }
        }
        else
        {
            if (Etype == EffectType.AllAtOnce)
            {
                EffectActive(caster, caster.isEnemy);
            }
        }



        CellsActivate(Etype, num, DownShield, caster);


    }

    public void DownShield(LineCell target, int num, Structure caster)
    {
        target.GetStructure().DownShield(num);
    }



    public override List<LineCell> Targets(Structure caster)
    {
        return caster.cell.row.OpposeRow.FrontCells(caster.cell, length);
    }

}
