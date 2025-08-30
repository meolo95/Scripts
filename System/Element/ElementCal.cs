using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "ElementCal", menuName = "Scriptable Object/ElementCal")]
public class ElementCal : ScriptableObject
{
    public float strongMultiplier = 1.3f;
    public float weakMultiplier = 0.7f;
    public float basicMultiplier = 1.0f;
}
