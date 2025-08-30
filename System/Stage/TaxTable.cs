using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "TaxTable", menuName = "Scriptable Object/TaxTable")]
public class TaxTable : ScriptableObject
{
    public int[] taxes;
}
