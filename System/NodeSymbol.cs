using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "NodeSymbol", menuName = "Scriptable Object/NodeSymbol")]
public class NodeSymbol : ScriptableObject
{
    public Sprite[] sprites;
    public Sprite[] spriteOutlines;
}
