using Demo_Project;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


[System.Serializable]
[CreateAssetMenu(fileName = "ElementalCleaving", menuName = "AbActive/Cleaving/ElementalCleaving")]
public class ElementCleaving : ElementAttack
{

    public EffectType Etype;

    public override void Activate(int num, LineCell target, Structure caster)
    {
    }


    public override void Activate(int num, Structure caster)
    {
        if (Etype == EffectType.AllAtOnce)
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

        CellsActivate(Etype, num, DamageApplyTogether, caster, null, AfterHit);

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
        return caster.cell.row.OpposeRow.AllCells;
    }


}