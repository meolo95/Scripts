using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingSetHpToShieldAttribute", menuName = "AbActive/CleavingSetHpToShieldAttribute")]
public class CleavingSetHpToShieldAttribute : AbActive
{
    public bool IsToAllies;

    public override int ReturnNumber(int input, Structure target, Structure caster)
    {
        return target.ShieldCalculation(input);
    }


    public override void Activate(int num, Structure caster)
    {

        foreach (var cell in Targets(caster))
        {
            if (cell.IsActive())
            {

                if (cell.GetStructure().GetElementType == elementType)
                {
                    cell.GetStructure().Hp = num;
                    cell.GetStructure().UpShield(ReturnNumber(cell.GetStructure().MaxHp, cell.GetStructure(), caster));
                }

            }
        }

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
}
