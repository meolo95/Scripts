using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "PlayerHpEvent", menuName = "Events/PlayerHpEvent")]
public class PlayerHpEvent : BasicEvent
{
    public bool isMax;

    public bool isAllies;

    public bool isPercent;

    public bool isMinus;


    public override bool Activate(int input, Structure caster)
    {

        if (isMinus)
        {
            input = -input;
        }

        if(isMax)
        {
            if (input < 0)
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play("EventHit"));
                ActionQueueManager.Instance.EnqueueVoidAction(() => EventManager.Instance.effect.Shake(0.2f, 50f));
                ActionQueueManager.Instance.EnqueueVoidActionAfter(() => EventManager.Instance.effect.screenEffect.SetAlpha(0.85f, 1f, 0), 2f);
            }
            else
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play("HealExplosion01"));
                ActionQueueManager.Instance.EnqueueVoidActionAfter(() => EventManager.Instance.effect.screenEffect.SetAlpha(0.85f, 1f, 1), 2f);
            }


            if (isAllies)
            {
                foreach (var ally in PlayerManager.Instance.fStructures)
                {
                    ally.MaxHpManu(input, isPercent);
                }
                caster.MaxHpManu(input, isPercent);
            }
            else
            {
                caster.MaxHpManu(input, isPercent);
            }

        }
        else
        {
            if (input < 0)
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play("EventHit"));
                ActionQueueManager.Instance.EnqueueVoidAction(() => EventManager.Instance.effect.Shake(0.2f, 50f));
                ActionQueueManager.Instance.EnqueueVoidActionAfter(() => EventManager.Instance.effect.screenEffect.SetAlpha(0.85f, 1f, 0), 2f);
            }
            else
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play("HealExplosion01"));
                ActionQueueManager.Instance.EnqueueVoidActionAfter(() => EventManager.Instance.effect.screenEffect.SetAlpha(0.85f, 1f, 1), 2f);
            }


            if (isAllies)
            {
                foreach (var ally in PlayerManager.Instance.fStructures)
                {
                    if (isPercent)
                    {
                        int temp = ally.MaxHp * input / 100;
                        ally.HpManu(temp);
                    }
                    else
                    {
                        ally.HpManu(input);
                    }
                }

                if (isPercent)
                {
                    int temp = caster.MaxHp * input / 100;
                    caster.HpManu(temp);
                }
                else
                {
                    caster.HpManu(input);
                }
            }
            else
            {

                if (isPercent)
                {
                    int temp = caster.MaxHp * input / 100;
                    caster.HpManu(temp);
                }
                else
                {
                    caster.HpManu(input);
                }
            }

        }


        return true;
    }

    public override bool If(int number, Structure caster)
    {
        if (isMinus)
        {
            number = -number;
        }

        if (number < 0)
        {
            if (caster.Hp > Mathf.Abs(number))
            {
                return true;
            }
            return false;
        }
        else
        {
            return true;
        }

    }


    public override string Setup(int input)
    {
        int temp = input;
        return temp.ToString();
    }

}
