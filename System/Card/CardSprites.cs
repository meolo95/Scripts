using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "CardSprites", menuName = "Scriptable Object/CardSprites")]
public class CardSprites : ScriptableObject
{
    public Sprite fire;
    public Sprite water;
    public Sprite earth;
    public Sprite wind;
    public Sprite lightning;
    public Sprite normal;

    public Sprite UIfire;
    public Sprite UIwater;
    public Sprite UIearth;
    public Sprite UIwind;
    public Sprite UIlightning;
    public Sprite UInormal;

    public Sprite[] tiers;
}
