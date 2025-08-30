using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "IfAlliesNumber", menuName = "AbActive/If/IfAlliesNumber")]
public class IfAlliesNumber : AbActive
{
    public EqualSign sign;

    public override bool If(int input)
    {

        if (sign == EqualSign.equal)
        {
            if (PlayerManager.Instance.fStructures.Count == input)
            {
                return true;
            }
            return false;
        }
        else if (sign == EqualSign.more)
        {
            if (PlayerManager.Instance.fStructures.Count >= input)
            {
                return true;
            }
            return false;
        }
        else
        {
            if (PlayerManager.Instance.fStructures.Count <= input)
            {
                return true;
            }
            return false;
        }
    }


}
