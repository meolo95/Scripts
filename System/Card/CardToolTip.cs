using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class KeywordToolTip
{
    //TooltipContent tooltip = new TooltipContent();

    public Sprite frontImage;
    public string frontNumber;

    public string header;
    public string description;


    public Sprite backImage;
    public string backNumber;
}


[System.Serializable]
public class KeywordCard
{
    public string header;
    public Property relatedProperty;
}


[System.Serializable]
public class KeywordRelic
{
    public string header;
    public Relics relatedRelic;
}