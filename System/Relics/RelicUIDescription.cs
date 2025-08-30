using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

[System.Serializable]
public class RelicUIDescription
{

    private string RemoveBrackets(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return input.Replace("[", "").Replace("]", "");
    }


    public string FormatRemovedBrackets(Relics relic)
    {
        return RemoveBrackets(FormatDescription(relic));
    }


    public string FormatDescription(Relics relic)
    {
        string formatted = LocalizationManager.GetLocalizedText(relic.Description);

        void ReplaceTokens(string prefix, Triple<RActive, int, int>[] activeArray, int addNumber = 0)
        {
            if (activeArray == null)
            {
                string key = $"{{{prefix}}}";
                if (formatted.Contains(key))
                {
                    formatted = formatted.Replace(key, addNumber.ToString());
                }
                return;
            }

            for (int i = 0; i < activeArray.Length; i++)
            {
                string key = $"{{{prefix}{i}}}";
                if (formatted.Contains(key))
                {
                    formatted = formatted.Replace(key, activeArray[i].Third.ToString());
                }
            }

            for (int i = 0; i < activeArray.Length; i++)
            {
                string key = $"{{{prefix}S{i}}}";
                if (formatted.Contains(key))
                {
                    formatted = formatted.Replace(key, activeArray[i].Value.ToString());
                }
            }
        }
        ReplaceTokens("ADD", null, relic.GetAddVolume);
        ReplaceTokens("Get", relic.GetActive);
        ReplaceTokens("BS", relic.BSActive);
        ReplaceTokens("MTS", relic.MTSActive);
        ReplaceTokens("MTE", relic.MTEActive);
        ReplaceTokens("ETS", relic.ETSActive);
        ReplaceTokens("ETE", relic.ETEActive);
        ReplaceTokens("A", relic.AActive);
        ReplaceTokens("CP", relic.CPActive);
        ReplaceTokens("CD", relic.CDActive);
        ReplaceTokens("H", relic.HActive);
        ReplaceTokens("BE", relic.BEActive);
        ReplaceTokens("CE", relic.CEActive);
        ReplaceTokens("CA", relic.CAActive);
        ReplaceTokens("AM", relic.AMActive);
        ReplaceTokens("M", relic.MActive);
        ReplaceTokens("K", relic.KActive);
        ReplaceTokens("AD", relic.ADActive);
        ReplaceTokens("HR", relic.HRActive);
        ReplaceTokens("CC", relic.CCActive);
        ReplaceTokens("AK", relic.AKActive);
        ReplaceTokens("AH", relic.AHActive);
        ReplaceTokens("AHd", relic.AHdActive);
        ReplaceTokens("HU", relic.HUActive);
        ReplaceTokens("Me", relic.MeActive);


        string colorHex = "#B300B3";

        MatchCollection matches = Regex.Matches(formatted, @"\[(.*?)\]");
        foreach (Match match in matches)
        {
            string keyword = match.Groups[1].Value;

            foreach (var key in ToolTipManager.Instance.Keywords.keywords)
            {
                if (keyword == key.header)
                {
                    // [키워드] → <color=...><b>키워드</b></color>
                    formatted = formatted.Replace(
                    $"[{key.header}]",
                    $"[<color={colorHex}><b>{key.header}</b></color>]"
                );
                }
            }
        }

        if (relic.isImprintable)
        {
            string imprint = LocalizationManager.GetLocalizedText("Imprintable");
            formatted += $" <color=#FFD700>{imprint}</color>";

        }


        return formatted;
    }



}
