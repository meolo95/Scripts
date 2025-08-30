using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "EveryTurnGiveBuffCells", menuName = "AbActive/EveryTurnGiveBuffCells")]
public class EveryTurnGiveBuffCells : AbActive
{
    public Buff buff;
    public override void Activate(int num, LineCell target, Structure caster)
    {

        List<LineCell> cells = Targets(target, activeTargets, caster);

        caster.cell.row.TurnEnd += () => Field(cells, caster, num);
    }

    public void Field(List<LineCell> cells, Structure caster, int input)
    {
        foreach (LineCell cell in cells)
        {
            if (cell.IsActive())
            {
                EffectActive(cell.GetStructure(), caster);
                cell.GetStructure().GiveBuff(input, buff);

            }
        }
    }

}
