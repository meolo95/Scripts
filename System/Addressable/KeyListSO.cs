using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "KeyListSO", menuName = "Scriptable Object/KeyListSO")]
public class KeyListSO : ScriptableObject
{
    public List<int> keys;

    public List<string> address;
}
