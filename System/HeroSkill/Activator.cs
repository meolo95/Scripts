using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Activator
{

    public void Active(Pair<AbActive, int>[] activePair, LineCell target, Structure caster, CombatType combat, Type type)
    {

        foreach (var active in activePair)
        {
            if (caster.state == State.Die)
            {
                StructureAction.Return();
                break;
            }

            if (!caster.cell.IsActive())
            {
                StructureAction.Return();
                break;
            }


            if (combat == CombatType.Melee)
            {
                if (active.Key is Melees)
                {
                    LineCell targetCell = MeleeTargeting(caster, activePair);
                    if (targetCell != null)
                    {
                        if (target != targetCell)
                        {
                            target = targetCell;
                            if (target != null)
                            {
                                StructureAction.Action(target, caster);
                            }
                        }
                    }
                    else
                    {
                        StructureAction.FailAction(caster);
                    }
                }
            }

            ActionQueueManager.Instance.EnqueueVoidAction(() => caster.PlayAnimation("IsSpell", true));

            if (caster.state == State.Die)
            {
                break;
            }

            if (!active.Key.If())
            {
                break;
            }
            if (!active.Key.If(active.Value))
            {
                break;
            }
            if (!active.Key.If(active.Value, caster))
            {
                break;
            }

            if (!active.Key.If(target))
            {
                break;
            }

            if (target != null)
            {
                if (!active.Key.If(active.Value, target.GetStructure(), caster))
                {
                    break;
                }
            }


            if (type == Type.TargetSpell)
            {
                if (target != null)
                {
                    active.Key.Activate(active.Value, target, caster);
                }
            }
            else
            {
                if (target != null && target.IsActive())
                {
                    active.Key.Activate(active.Value, target, caster);
                }
            }


            active.Key.Activate(active.Value);
            active.Key.Activate(active.Value, caster);

            active.Key.Delay();
        }

        ActionQueueManager.Instance.EnqueueVoidAction(() => caster.PlayAnimation("IsSpell", false));

        if (combat == CombatType.Melee)
        {
            StructureAction.PublicReturns(caster);

            if (caster.state != State.Die)
            {
                caster.MeleeEvent();
            }

        }


    }

    public LineCell MeleeTargeting(Structure caster, Pair<AbActive, int>[] active)
    {
        LineCell temp = null;

        for (int i = 0; i < active.Length; i++)
        {


            foreach (var targetCell in active[i].Key.Targets(caster))
            {
                if (targetCell.IsActive())
                {
                    temp = targetCell;

                    return temp;
                }
            }
        }

        return temp;
    }

}
