using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Blur", menuName = "BuffSO/Blur")]
public class Blur : PowerBuff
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
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.SetBlur(true));
                }
                else
                {
                    ActionQueueManager.Instance.EnqueueVoidAction(() => caster.SetBlur(false));
                }
            }
            

        }

    }

    public override Buff buff
    {
        get { return Buff.Blur; }
    }
}
