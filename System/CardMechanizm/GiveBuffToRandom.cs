using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GiveBuffToRandom", menuName = "AbActive/GiveBuffToRandom")]
public class GiveBuffToRandom : GiveBuff
{

    public override void Activate(int num, LineCell target, Structure caster)
    {
    }

    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

        if (cells.Count > 0)
        {
            Structure Randomtarget = cells[Utils.GetRandomIndex(0, cells.Count)].GetStructure();
            EffectActive(Randomtarget, caster);
            Randomtarget.GiveBuff(ReturnNumber(num), buff);
        }


    }

    public override List<LineCell> Targets(Structure caster)
    {
        return caster.cell.row.OpposeRow.AllActiveCells();
    }
}
