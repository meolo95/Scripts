using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RelicsUI : RelicsInfo
{
    public bool isUsing;

    [SerializeField] protected Sprite empty;
    [SerializeField] protected TextMeshProUGUI stackText;
    [SerializeField] protected RectTransform rect;

    bool check;
    public bool Check
    {
        get
        {
            return check;
        }
        set
        {
            check = value;
            deco.SetSelected(check);
        }
    }

    public ButtonDeco deco;

    public override void Click()
    {
        if (TurnManager.Instance.turn == ETurn.Myturn || TurnManager.Instance.turn == ETurn.AlliesTurn || TurnManager.Instance.turn == ETurn.EnemyTurn)
        {
            return;
        }

        if (relics != null)
        {
            Check = clickHandler.HandleClick(relics);
        }
    }

    //Relics relics;

    public override void SetUp(Relics relics)
    {
        this.relics = relics;
        
        
        RelicsManager.Instance.OnStackChanged += UIupdate;
    }

    public void Activate()
    {
        isUsing = true;
        image.sprite = relics.sprite;
        if (relics.stack == 0)
        {
            stackText.text = "";
        }
        else
        {
            stackText.text = relics.stack.ToString();
        }
        
    }

    public override void DeActivate()
    {
        //RelicsManager.Instance.OnStackChanged -= UIupdate;

        //RelicsManager.Instance.UnUse(relics);

        relics = null;
        isUsing = false;
        image.sprite = empty;
        stackText.text = null;
    }

    public void UnRegister()
    {
        RelicsManager.Instance.OnStackChanged -= UIupdate;
    }

    public void UIupdate()
    {
        if (relics.stack == 0)
        {
            stackText.text = "";
        }
        else
        {
            stackText.text = relics.stack.ToString();
        }
    }

    public void OnMouseBattle()
    {

    }

}
