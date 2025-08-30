using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[System.Serializable]
public class TooltipContent
{
    public Sprite frontImage;
    public string frontNumber;

    public string header;

    [TextArea(3, 10)]
    public string content;


    public Sprite backImage;
    public string backNumber;

    //public bool isBehavior;
    public BehaviorType bType = BehaviorType.None;
}

    public enum BehaviorType
    {
        None,       // 일반 툴팁 (버프 등)
        Ally,       // 아군 행동 툴팁
        Enemy       // 적군 행동 툴팁
    }