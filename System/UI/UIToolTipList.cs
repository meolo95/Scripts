using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "UIToolTipList", menuName = "Scriptable Object/UIToolTipList")]
public class UIToolTipList : ScriptableObject
{
    public TooltipContent[] UiTooltips;



    public TooltipContent KeywordToolTip(string keyword)
    {
        TooltipContent tempContent = new TooltipContent();
        foreach (var tooltip in UiTooltips)
        {
            if (tooltip.header == keyword)
            {
                tempContent.header = LocalizationManager.GetLocalizedText(tooltip.header);
                tempContent.content = LocalizationManager.GetLocalizedText(tooltip.content);
                return tempContent;
            }
        }
        return null;
    }

    
}
