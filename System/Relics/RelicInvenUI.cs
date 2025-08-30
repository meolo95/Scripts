using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RelicInvenUI : RelicsUI
{
    public GameObject portriat;

    [SerializeField] protected Image PortraitBase;
    [SerializeField] protected Image PortraitPart;

    public void SetPortrait(Portrait portrait)
    {
        this.portriat.gameObject.SetActive(true);

        PortraitBase.sprite = portrait.baseCharacter;
        PortraitPart.sprite = portrait.parts;
    }

    public void OffPortrait()
    {
        portriat.gameObject.SetActive(false);
    }

    public override void Click()
    {
        if (TurnManager.Instance.turn == ETurn.Myturn || TurnManager.Instance.turn == ETurn.AlliesTurn || TurnManager.Instance.turn == ETurn.EnemyTurn)
        {
            return;
        }

        if (relics != null)
        {
            Check = clickHandler.HandleClickUI(relics, this);
        }
    }
}
