using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Sleep", menuName = "BuffSO/Sleep")]
public class Sleep : PowerBuff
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
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.SetSleep(true));
                }
                else
                {
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.SetSleep(false));
                }
            }
            

        }

    }

    public override Buff buff
    {
        get { return Buff.Sleep; }
    }
}
