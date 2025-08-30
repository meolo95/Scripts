using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfInput", menuName = "AbActive/If/IfInput")]
public class IfInput : AbActive
{
    public EqualSign sign;
    public int addNumber;

    public override bool If(int input)
    {
        if (sign == EqualSign.equal)
        {
            if (StageManager.Instance.Moneys.Money == input)
            {
                return true;
            }
            return false;
        }
        else if (sign == EqualSign.more)
        {
            if (StageManager.Instance.Moneys.Money >= input)
            {
                return true;
            }
            return false;
        }
        else
        {
            if (StageManager.Instance.Moneys.Money <= input)
            {
                return true;
            }
            return false;
        }
    }


}
