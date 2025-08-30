using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "IfHandCount", menuName = "AbActive/IfHandCount")]
public class IfHandCount : AbActive
{

    public override bool If(int input)
    {
        if(CardManager.Instance.Hand.Count < input)
        {
            return true;
        }
        return false;
    }
}
