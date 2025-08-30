using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "LoseRelicEvent", menuName = "Events/LoseRelicEvent")]
public class LoseRelicEvent : BasicEvent
{
    Relics relic;
    public bool isNonText;

    public override bool Activate(int input)
    {
        RelicsManager.Instance.Lose(relic);


        //UIEffectManager.Instance.VFXPull("CardTrail", new Vector3(960, 540f, 0f), new Vector3(920f + 1000f, 510f + 30f, 0f), 1f);

        return true;
    }

    public override string Setup(int input)
    {
        relic = RelicsManager.Instance.RandomOwnRelics();


        return "+" + LocalizationManager.GetLocalizedText(relic.Name) + "+";
    }

    public override Relics ReturnRelic()
    {
        if (isNonText)
        {
            return null;
        }

        return relic;
    }

    public override bool If()
    {
        if (RelicsManager.Instance.relicInven.holdingRelics.Count >= 1)
        {
            return true;
        }
        return false;
    }
}
