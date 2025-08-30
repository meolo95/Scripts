using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "MoneyEvent", menuName = "Events/MoneyEvent")]
public class MoneyEvent : BasicEvent
{
    int temp = 0;

    public override bool Activate(int input, Structure caster)
    {

        StageManager.Instance.Moneys.MoneySet(input);

        return true;
    }

    public override bool If(int number, Structure caster)
    {
        if (number < 0)
        {
            if (StageManager.Instance.Moneys.Money >= Mathf.Abs(number))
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
        temp = input;
        return "+" + temp.ToString() + "G" + "+";
    }


}
