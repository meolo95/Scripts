using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

[System.Serializable]
public class BuffDescription
{
    TooltipContent tooltip = new TooltipContent();

    public string header;
    public string description;


    public string Format(int Number)
    {
        //StringBuilder formattedDescription = new StringBuilder();

        string placeholder = "{n}";
        string temp = LocalizationManager.GetLocalizedText(description);
        temp = temp.Replace(placeholder, Number.ToString());

        string colorHex = "#B300B3";

        

        MatchCollection matches = Regex.Matches(temp, @"\[(.*?)\]");

        foreach (Match match in matches)
        {
            string keyword = match.Groups[1].Value;

            // 등록된 키워드 목록과 비교
            foreach (var key in ToolTipManager.Instance.Keywords.keywords)
            {
                if (keyword == key.header) // 정확히 일치해야만 치환
                {

                    // [] 전체를 치환 (예: [취약] → (색칠된 취약))
                    temp = temp.Replace(
                    $"[{key.header}]",
                    $"[<color={colorHex}><b>{key.header}</b></color>]"
                );
                }
            }
        }

        return temp;
    }

    public TooltipContent TooltipReturn(int Number, Sprite sprite)
    {
        tooltip.header = LocalizationManager.GetLocalizedText(header);
        tooltip.content = Format(Number);

        tooltip.frontImage = sprite;
        if (Number > 0)
        {
            tooltip.frontNumber = "+" + Number.ToString();
        }
        else if (Number < 0)
        {
            tooltip.frontNumber = Number.ToString();
        }
        return tooltip;
    }
}
