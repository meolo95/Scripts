using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpriteList", menuName = "Scriptable Object/SpriteList")]
public class SpriteList : ScriptableObject
{
    public Sprite[] sprites;
}
