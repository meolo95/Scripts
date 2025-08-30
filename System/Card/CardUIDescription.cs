using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public class CardUIDescription
{
    //Pair<AbActive, int[]>[] activePair;
    PairSet[] activePair;
    int enforce;

    public string PrivateDescription;
    CombatType combat;
    CardType cardType;
    Type type;
    Property property;

    Color gold = new Color(0.7f, 0f, 0.7f, 1f);

    public CardUIDescription(PairSet[] activePair, int enforce, string privateDescription, Property property)
    {
        this.activePair = activePair;
        this.enforce = enforce;

        PrivateDescription = privateDescription;
        this.combat = property.combat;
        cardType = property.cardType;
        this.type = property.type;
        this.property = property;
    }


    private string RemoveBrackets(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return input.Replace("[", "").Replace("]", "");
    }


    public string FormatRemovedBrackets()
    {
        return RemoveBrackets(Format());
    }


    public string Format()
    {
        StringBuilder formattedDescription = new StringBuilder();


        if (property.DrawActive)
        {
            formattedDescription.AppendLine("[" + TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-000-Header"), gold) + "]");
        }

        if (property.isInitiation)
        {
            formattedDescription.AppendLine("[" + TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-093-Header"), gold) + "]");
        }

        if (combat == CombatType.Melee)
        {
            formattedDescription.AppendLine("[" + TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-001-Header"), gold) + "]");
        }

        if (type == Type.Attack)
        {
            //formattedDescription.AppendLine("대상 지정");
        }

        //if (cardType == CardType.)
        switch (cardType)
        {
            case CardType.Strike:
                //formattedDescription.AppendLine("타격");
                break;
            case CardType.skill:
                //formattedDescription.AppendLine("스킬");
                break;
            case CardType.Magic:
                //formattedDescription.AppendLine("주문");
                break;
        }

        formattedDescription.Append(LocalizationManager.GetLocalizedText(PrivateDescription));
        for (int i = 0; i < activePair[enforce].pairSet.Length; i++)
        {
            string placeholder = "{" + i + "}";
            int adjustedNumber = GetEnforceCal(activePair[enforce].pairSet[i]);
            formattedDescription.Replace(placeholder, adjustedNumber.ToString());
        }

        MatchCollection matches = Regex.Matches(formattedDescription.ToString(), @"\[(.*?)\]");

        foreach (Match match in matches)
        {
            string keyword = match.Groups[1].Value;

            // 등록된 키워드 목록과 비교
            foreach (var key in ToolTipManager.Instance.Keywords.keywords)
            {
                if (keyword == key.header) // 정확히 일치해야만 치환
                {
                    string colored = TextParsing.Coloring("[" + key.header + "]", gold);

                    // [] 전체를 치환 (예: [취약] → (색칠된 취약))
                    formattedDescription.Replace("[" + key.header + "]", colored);
                }
            }
        }
        formattedDescription.AppendLine("");

        if (property.IsExtiction)
        {
            formattedDescription.AppendLine("[" + TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-045-Header"), gold) + "]");
        }
        if (property.isTemporary)
        {
            formattedDescription.AppendLine("[" + TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-126-Header"), gold) + "]");
        }


        return formattedDescription.ToString();

    }


    public int GetEnforceCal(Pair<AbActive, int> active)
    {
        return active.Value;
    }
}
