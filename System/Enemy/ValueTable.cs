using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ValueTable", menuName = "Scriptable Object/ValueTable")]
public class ValueTable : ScriptableObject
{
    public Values[] FloorValue = new Values[4];
}

[System.Serializable]
public class Values
{
    public int[] value = new int[5];
}
