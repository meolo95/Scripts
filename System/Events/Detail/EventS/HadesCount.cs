using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "HadesCount", menuName = "Events/HadesCount")]
public class HadesCount : BasicEvent
{
    public bool isMinus;

    public override bool Activate(int input)
    {
        if (isMinus)
        {
            input = -input;
        }
        StageManager.Instance.plutoSystem.CountPlus(input);

        return true;
    }

    public override TooltipContent ReturnTooltip()
    {
        TooltipContent content = new TooltipContent();

#if DEMO_BUILD

        content.header = "DemoEventDangerLevel-Header";
        content.content = "DemoEventDangerLevel-Description";

#else
        content.header = "EventDangerLevel-Header";
        content.content = "EventDangerLevel-Description";
#endif
        return content;
    }

    public override string Setup(int input)
    {
        return input.ToString();
    }
}