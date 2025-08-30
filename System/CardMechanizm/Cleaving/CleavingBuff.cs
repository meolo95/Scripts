using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "CleavingBuff", menuName = "AbActive/Cleaving/CleavingBuff")]
public class CleavingBuff : GiveBuff
{
    public EffectType eType;
    public bool IsToAllies;


    public override void Activate(int num, LineCell target, Structure caster)
    {
    }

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
        CellsActivate(eType, num, buff, BuffApply, caster);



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
