using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "CardPanelOn", menuName = "Events/CardPanelOn")]
public class CardPanelOn : BasicEvent
{
    public ClickType clickType;

    public override bool Activate(int input)
    {
        if (StageManager.Instance.OriginBase().Count == 0)
        {
            return true;
        }

        switch (clickType)
        {
            case ClickType.Remove:
                if (StageManager.Instance.OriginBase().Count <= 6)
                {
                    return false;
                }

                ReinforceManager.Instance.isPriced = false;
                IngameUIManager.Instance.ShowRemoveDeck(); break;
            case ClickType.Reinforce:
                if (StageManager.Instance.OriginEnforceBase().Count == 0)
                {
                    return true;
                }

                IngameUIManager.Instance.ShowReinDeck(); break;
            case ClickType.Change:
                if (StageManager.Instance.OriginBase().Count == 0)
                {
                    return true;
                }

                IngameUIManager.Instance.ShowChangeDeck(); break;
            case ClickType.None:
                break;
        }

        return true;
    }
}
