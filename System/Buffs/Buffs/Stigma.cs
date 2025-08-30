using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Stigma", menuName = "BuffSO/Stigma")]
public class Stigma : PowerBuff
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
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.SetStigma(true));
                }
                else
                {
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.SetStigma(false));
                }
            }
            

        }

    }

    public override Buff buff
    {
        get { return Buff.Stigma; }
    }
}
