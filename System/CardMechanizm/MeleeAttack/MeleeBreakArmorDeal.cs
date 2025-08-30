using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[CreateAssetMenu (fileName = "MeleeBreakArmorDeal", menuName = "AbActive/Melee/MeleeBreakArmorDeal")]
public class MeleeBreakArmorDeal : MeleeElement
{

    public EffectSO addEffect;
    public int length;

    public override void Activate(int num, Structure caster)
    {
        List<LineCell> cells = Targets(caster);

        if (cells != null)
        {
            foreach (LineCell cell in cells)
            {
                if (cell.IsActive())
                {
                    if (cell.GetStructure().Shield < caster.Shield)
                    {

                        AddEffectActive(cell.GetStructure(), caster);
                        cell.GetStructure().DownShield(cell.GetStructure().Shield);
                    }

                    EffectActive(cell.GetStructure(), caster);
                    cell.GetStructure().GetDemageByCaster(ReturnNumber(num, cell.GetStructure(), caster), caster, true, isPiercing);

                    break;
                }
            }
        }

    }

    public void AddEffectActive(Structure target, Structure caster)
    {
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => addEffect.Excute(target, caster), addEffect.Time);
    }

}
