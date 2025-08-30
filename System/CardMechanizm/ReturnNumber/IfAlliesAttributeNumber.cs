using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[System.Serializable]
[CreateAssetMenu(fileName = "IfAlliesAttributeNumber", menuName = "AbActive/If/IfAlliesAttributeNumber")]
public class IfAlliesAttributeNumber : AbActive
{
    public EqualSign sign;

    public List<Structure> AttributeStructure()
    {
        List<Structure> temp = new List<Structure>();
        List<Structure> frStructures = PlayerManager.Instance.FriendlyStructures;

        foreach (var str in frStructures)
        {
            if (str.GetElementType == elementType)
            {
                temp.Add(str);
            }
        }


        return temp;
    }

    public override int ReturnNumber(int input)
    {
        return AttributeStructure().Count;
    }

    public override bool If(int input)
    {

        if (sign == EqualSign.equal)
        {
            if (ReturnNumber(input) == input)
            {
                return true;
            }
            return false;
        }
        else if (sign == EqualSign.more)
        {
            if (ReturnNumber(input) >= input)
            {
                return true;
            }
            return false;
        }
        else
        {
            if (ReturnNumber(input) <= input)
            {
                return true;
            }
            return false;
        }
    }


}
