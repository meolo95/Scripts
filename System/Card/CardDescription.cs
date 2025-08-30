using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CardDescription
{
    public List<string> Description = new List<string>();
    //Pair<AbActive, int[]>[] activePair;
    PairSet[] activePair;
    int enforce;
    Structure caster;
    //TooltipContent tooltip = new TooltipContent();
    public string PrivateDescription;
    CombatType combat;
    CardType cardType;
    Type type;
    Property property;

    Color gold = new Color(0.7f, 0f, 0.7f, 1f);
    Color green = new Color(0f, 1f, 0.07f, 1f);
    Color red = new Color(1f, 0.046f, 0f, 1f);

    public CardDescription(PairSet[] activePair, int enforce, string privateDescription, Property property)
    {
        this.activePair = activePair;
        foreach (var pair in activePair[enforce].pairSet)
        {
            if (pair == null)
            {
                Debug.Log(property.name + "activeNull");
                continue;
            }
            if (pair.Key == null)
            {
                Debug.Log(property.name + "activeNull");
                continue; 
            }

            Description.Add(pair.Key.Description);
        }
        this.enforce = enforce;
        PrivateDescription = privateDescription;
        this.combat = property.combat;
        cardType = property.cardType;
        this.type = property.type;
        this.property = property;
        caster = PlayerManager.Instance.pStructure;
    }

    public void SetEnforce(int enforce, string PrivateDescription)
    {
        Description.Clear();
        foreach (var pair in activePair[enforce].pairSet)
        {
            if (pair == null)
            {
                Debug.Log(property.name + "activeNull");
                continue;
            }
            if (pair.Key == null)
            {
                Debug.Log(property.name + "activeNull");
                continue;
            }

            Description.Add(pair.Key.Description);
        }
        this.enforce = enforce;
        this.PrivateDescription = PrivateDescription;
    }


    public void AddSetUp(int enforce)
    {
        this.enforce = enforce;
    }

    public string StringOnly()
    {
        StringBuilder StringOnlyDescription = new StringBuilder();

        if (property.DrawActive)
        {
            StringOnlyDescription.AppendLine("[" + LocalizationManager.GetLocalizedText("Keyword-000-Header") + "]");
        }

        if (property.isInitiation)
        {
            StringOnlyDescription.AppendLine("[" + LocalizationManager.GetLocalizedText("Keyword-093-Header") + "]");
        }

        if (combat == CombatType.Melee)
        {
            StringOnlyDescription.AppendLine("[" + LocalizationManager.GetLocalizedText("Keyword-001-Header") + "]");
        }

        if (type == Type.Attack)
        {
            //StringOnlyDescription.AppendLine("대상 지정");
        }

        

        //if (cardType == CardType.)
        switch(cardType)
        {
            case CardType.Strike:
                //StringOnlyDescription.AppendLine("타격");
                break;
            case CardType.skill:
                //StringOnlyDescription.AppendLine("스킬");
                break;
            case CardType.Magic:
                //StringOnlyDescription.AppendLine("주문");
                break;
         }

        if (PrivateDescription == "")
        {
            for (int i = 0; i < activePair.Length; i++)
            {
                StringOnlyDescription.Append(Description[i]);
            }
        }
        else
        {
            StringOnlyDescription.Append(LocalizationManager.GetLocalizedText(PrivateDescription));
        }

        if (property.IsExtiction)
        {
            StringOnlyDescription.AppendLine("[" + LocalizationManager.GetLocalizedText("Keyword-045-Header") + "]");
        }
        if (property.isTemporary)
        {
            StringOnlyDescription.AppendLine("[" + LocalizationManager.GetLocalizedText("Keyword-126-Header") + "]");
        }

        return StringOnlyDescription.ToString();
        
    }

    private string RemoveBrackets(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return input.Replace("[", "").Replace("]", "");
    }

    
    public string FormatRemovedBrackets(Structure target)
    {
        return RemoveBrackets(Format(target));
    }

    public string Format(Structure target, bool isBlack = true)
    {
        StringBuilder formattedDescription = new StringBuilder();

        if (property.DrawActive)
        {
            formattedDescription.AppendLine(TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-000-Header"), gold));
        }

        if (property.isInitiation)
        {
            formattedDescription.AppendLine(TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-093-Header"), gold));
        }

        if (combat == CombatType.Melee)
        {
            formattedDescription.AppendLine(TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-001-Header"), gold));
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

        if (PrivateDescription == "")
        {
        }
        else
        {
            formattedDescription.Append(LocalizationManager.GetLocalizedText(PrivateDescription));
            for (int i = 0; i < activePair[enforce].pairSet.Length; i++)
            {
                string placeholder = "{" + i + "}";
                formattedDescription.Replace(placeholder, $"{Replacer(i, target, isBlack)}");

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
        }

        if (property.IsExtiction)
        {
            formattedDescription.AppendLine("");
            formattedDescription.AppendLine(TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-045-Header"), gold));
        }
        if (property.isTemporary)
        {
            formattedDescription.AppendLine(TextParsing.Coloring(LocalizationManager.GetLocalizedText("Keyword-126-Header"), gold));
        }

        return formattedDescription.ToString();

    }

    public string Replacer(int i, Structure target, bool isBlack = true)
    {
        int baseValue = activePair[enforce].pairSet[i].Value;
        int adjusted = AdjustedNumber(target, activePair[enforce].pairSet[i]);
        int reversed = AdjustedNumber(target, activePair[enforce].pairSet[i], true);

        //bool isSame = Mathf.Abs(adjusted - reversed) <= 0;
        bool isSame = reversed == -2;

        if (isSame)
        {
            return Colorize(adjusted, baseValue, false, isBlack);
        }

        bool isFront = caster.line == Line.Front;

        string main = Colorize(adjusted, baseValue, false, isBlack);
        string sub = Colorize(reversed, baseValue, true, isBlack);


        string slash = "<size=65%>/</size>";

        string frontIcon = GetSpriteIcon(6, isFront, isBlack);
        string backIcon = GetSpriteIcon(7, !isFront, isBlack);

        if (caster.line == Line.Front)
            return $"{frontIcon}{main}{slash}{backIcon}{sub}";
        else
            return $"{frontIcon}{sub}{slash}{backIcon}{main}";


    }

    private string GetSpriteIcon(int index, bool isReversed, bool isBlack = true)
    {
        string color = isReversed ? "#000000" : "#000000AA";;
        if (!isBlack)
        {
            color = isReversed ? "#FFFFFF" : "#FFFFFFAA";
        }
        
        string size = isReversed ? "125%" : "75%";

        return $"<size={size}><sprite={index} color={color}></size>";
    }


    private string Colorize(int value, int baseline, bool isReversed, bool isBlack = true)
    {
        string colorHex;

        if (value > baseline)
            colorHex = "#00C47A"; // green
        else if (value < baseline)
            colorHex = "#FF0000"; // red
        else
        {
            if (isBlack)
            {
                colorHex = "#000000";
            }
            else
            {
                colorHex = "#FFFFFF";
            }
        }

        // 알파 조정
        if (isReversed)
            colorHex += "AA";

        string colored = $"<color={colorHex}>{value}</color>";

        if (isReversed)
        {
            return $"<size=70%>{colored}</size>";
        }
        else
        {
            return $"<size=140%>{colored}</size>";
        }
    }



    public int AdjustedNumber(Structure target, Pair<AbActive, int> active, bool isReversed = false)
    {
        return GetInterCal(caster, active, isReversed);
    }

    public int GetTargetCal(Structure target, Structure caster, Pair<AbActive, int> active)
    {
        int trueNumber = active.Value;

        int returnNumber = active.Key.ReturnNumber(active.Value);
        if (returnNumber != -1)
        {
            trueNumber = returnNumber;
        }
        returnNumber = active.Key.ReturnNumber(active.Value, caster);
        if (returnNumber != -1)
        {
            trueNumber = returnNumber;
        }
        returnNumber = active.Key.ReturnNumber(active.Value, target, caster);
        if (returnNumber != -1)
        {
            trueNumber = returnNumber;
        }
        return trueNumber;
    }

    public int GetInterCal(Structure caster, Pair<AbActive, int> active, bool isReversed = false)
    {
        int interNumber = active.Value;
        int returnNumber = active.Key.InterNumberPreview(active.Value, caster, isReversed);

        if (!isReversed)
        {


            returnNumber = active.Key.InterNumber(active.Value, caster);

            if (returnNumber != -1)
            {
                interNumber = returnNumber;
            }
            else
            {

            }
        }
        else
        {
            interNumber = returnNumber;
        }


        return interNumber;
    }
}
