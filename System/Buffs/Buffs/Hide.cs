using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Hide", menuName = "BuffSO/Hide")]
public class Hide : PowerBuff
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
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.SetHide(true));
                }
                else
                {
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.SetHide(false));
                }
            }
            

        }

    }

    public override Buff buff
    {
        get { return Buff.Hide; }
    }
    public override int GiveBuff(int input)
    {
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
