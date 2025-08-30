using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Taunt", menuName = "BuffSO/Taunt")]
public class Taunt : PowerBuff
{


    public override int Number
    {
        get
        {
            return number;
        }
        set
        {
            number = value;
            if (caster != null)
            {
                if (number != 0)
                {
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.GetTaunt(true));
                }
                else
                {
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.GetTaunt(false));
                }
            }


        }

    }

    public override Buff buff
    {
        get { return Buff.Taunt; }
    }
    public override int GiveBuff(int input)
    {
        //base.GiveBuff(input);
        Number += input;
        if (!isPossibleToMinus)
        {
            if (Number < 0)
            {
                Number = 0;
            }
        }
        if (TurnManager.Instance.turn != ETurn.ReadyTurn && TurnManager.Instance.turn != ETurn.ChooseTurn)
        {
            GlobalEventManager.Instance.OnHideOrTaunt();
        }
        return Number;
    }
}
