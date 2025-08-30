using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "GiveShieldRandomAllies", menuName = "AbActive/Shield/GiveShieldRandomAllies")]
public class GiveShieldRandomAllies : GiveShield
{

    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

        Structure Randomtarget = cells[Utils.GetRandomIndex(0, cells.Count)].GetStructure();
        EffectActive(Randomtarget, caster);
        ShieldEffect(Randomtarget, caster);
        //Randomtarget.UpShield(ReturnNumber(num, Randomtarget, caster));
        ShieldApply(Randomtarget.cell, num, caster);
    }


    public override List<LineCell> Targets(Structure caster)
    {
        return caster.cell.row.AllActiveCells();
    }

}
