using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetRelicEvent", menuName = "Events/GetRelicEvent")]
public class GetRelicEvent : BasicEvent
{
    public Relics relic;
    public bool isRandom;
    public bool isNonText;

    public override bool Activate(int input)
    {
        RelicsManager.Instance.Get(relic);

        return true;
    }

    public override string Setup(int input)
    {
        if (isRandom)
        {
            if (input == -1)
            {
                relic = RelicsManager.Instance.RandomRelic();
            }
            else
            {
                relic = RelicsManager.Instance.RandomRelic(input);

            }
        }

        if (relic == null)
        {
            return "+" + "None!!" + "+";
        }

        return "+" + LocalizationManager.GetLocalizedText(relic.Name) + "+";
    }

    public override Relics ReturnRelic()
    {
        if (!isNonText)
        {
            return relic;
        }
        return null;
    }
}
