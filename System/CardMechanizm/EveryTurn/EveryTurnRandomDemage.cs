using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[System.Serializable]
[CreateAssetMenu(fileName = "EveryTurnRandomElementalDemage", menuName = "AbActive/EveryTurnRandomElementalDemage")]
public class EveryTurnRandomElementalDemage : ElementAttack
{
    public override void Activate(int num, LineCell target, Structure caster)
    {
        List<LineCell> cells = Targets(target, activeTargets, caster);

        int input = ReturnNumber(num, target.GetStructure(), caster);
        caster.cell.row.TurnEnd += () => Field(cells, caster, input);
    }

    public void Field(List<LineCell> cells, Structure caster, int input)
    {
        List<LineCell> tempCell = new List<LineCell> ();
        tempCell.Clear ();
        foreach (LineCell cell in cells)
        {
            if (cell.IsActive())
            {
                tempCell.Add(cell);
            }
        }
        if (tempCell.Count > 0)
        {
            Structure target = tempCell[Utils.GetRandomIndex(0, tempCell.Count)].GetStructure();
            if (target != null)
            {
                EffectActive(target, caster);
                target.GetDemage(input);
            }
        }
        
    }

    public override bool Predict(int num, LineCell target, Structure caster)
    {
        foreach (LineCell cell in Targets(target, activeTargets, caster))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUISetUp(num, ReturnNumber(num, cell.GetStructure(), caster), ReturnNumber(ForceNumber(100, caster), cell.GetStructure(), caster), elementType);
            }
        }
        return true;
    }
}
