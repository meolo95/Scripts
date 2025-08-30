using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "DemageRandomElement", menuName = "AbActive/Element/DemageRandomElement")]
public class DemageRandomElement : ElementAttack
{


    public override void Activate(int num, Structure caster)
    {

        List<LineCell> cells = Targets(caster);

        if (cells.Count > 0)
        {
            Structure Randomtarget = cells[Utils.GetRandomIndex(0, cells.Count)].GetStructure();
            EffectActive(Randomtarget, caster);
            Randomtarget.GetDemageByCaster(ReturnNumber(num, Randomtarget, caster), caster);
        }
        


    }
    public override bool Predict(int num, Structure caster)
    {
        foreach (LineCell cell in Targets(caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumber(ForceNumber(100, caster), cell.GetStructure(), caster), elementType);
            }
        }
        return true;
    }

    public override List<LineCell> Targets(Structure caster)
    {
        return caster.cell.row.OpposeRow.AllActiveCells();
    }

}