using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class ActiveDescription
{
    //public string[] Description;
    public List<string> Description = new List<string>();
    public Pair<AbActive, int>[] activePair;
    string PrivateDescription;

    string header;

    Structure caster;
    TooltipContent tooltip = new TooltipContent();

    public ActiveDescription(Structure caster)
    {
        this.caster = caster;
    }

    public void SetUp(Pair<AbActive, int>[] activePair, string header, string PrivateDescription)
    {
        this.activePair = activePair;
        foreach (var pair in activePair)
        {
            Description.Add(pair.Key.Description);
        }
        this.header = LocalizationManager.GetLocalizedText(header);
        this.PrivateDescription = LocalizationManager.GetLocalizedText(PrivateDescription);
    }

    public virtual string Format(Structure target)
    {
        StringBuilder formattedDescription = new StringBuilder();
        if (PrivateDescription == "")
        {
            int count = 1;
            Description.Clear();
            foreach (var pair in activePair)
            {
                Description.Add(pair.Key.Description);
            }
            for (int i = 0; i < activePair.Length; i++)
            {
                if (i == 0)
                {
                    string placeholder = "{n}";
                    int adjustedNumber = AdjustedNumber(target, activePair[i]);
                    Description[i] = Description[i].Replace(placeholder, adjustedNumber.ToString());
                    formattedDescription.Append(Description[i]);
                }
                if (i != 0)
                {
                    if (activePair[i - 1].Key.GetType() != activePair[i].Key.GetType())
                    {
                        if (count != 1)
                        {
                            formattedDescription.Append(" * " + count);
                            count = 1;
                        }

                        string placeholder = "{n}";
                        int adjustedNumber = AdjustedNumber(target, activePair[i]);
                        Description[i] = Description[i].Replace(placeholder, adjustedNumber.ToString());
                        formattedDescription.Append(Description[i]);
                    }
                    else
                    {
                        count++;
                        if (i == activePair.Length - 1)
                        {
                            formattedDescription.Append(" * " + count);
                            count = 1;
                        }
                    }
                }
            }
        }
        else
        {
            formattedDescription.Append(PrivateDescription);
            for (int i = 0; i < activePair.Length; i++)
            {
                string placeholder = "{" + i + "}";
                int adjustedNumber = AdjustedNumber(target, activePair[i]);
                formattedDescription.Replace(placeholder, adjustedNumber.ToString());

            }
            foreach (var key in ToolTipManager.Instance.Keywords.keywords)
            {
                if (formattedDescription.ToString().Contains(key.header))
                {
                    formattedDescription.Replace(key.header, $"<color=#B300B3><b>{key.header}</b></color>");
                }
            }
        }
        

        

        return formattedDescription.ToString();

    }

    public TooltipContent TooltipReturn(string content)
    {
        tooltip.content = content;
        tooltip.header = header;
        if (caster is EnemyStructure enemy)
        {
            tooltip.frontImage = enemy.GetBehaviorIcon();
        }


        return tooltip;
    }

    public TooltipContent TooltipBeforeActive()
    {
        tooltip.frontImage = null;
        tooltip.content = LocalizationManager.GetLocalizedText("EnemyBeforeContent");
        tooltip.header = LocalizationManager.GetLocalizedText("EnemyBeforeHeader");
        return tooltip;
    }

    public TooltipContent TooltipSleepActive()
    {
        tooltip.frontImage = null;
        tooltip.content = LocalizationManager.GetLocalizedText("EnemySleepContent");
        tooltip.header = LocalizationManager.GetLocalizedText("EnemySleepHeader");
        return tooltip;
    }


    public int AdjustedNumber(Structure target, Pair<AbActive, int> active)
    {
        if (target != null)
        {
            return GetInterCal(caster, active);
        }
        else
        {
            return GetInterCal(caster, active);
        }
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

    public int GetInterCal(Structure caster, Pair<AbActive, int> active)
    {
        int interNumber = active.Value;
        int returnNumber = active.Key.InterNumber(active.Value, caster);
        if (returnNumber != -1)
        {
            interNumber = returnNumber;
        }
        return interNumber;
    }
}
