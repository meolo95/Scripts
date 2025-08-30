using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class CardPanel : MonoBehaviour
{
    public new TextMeshProUGUI name;
    public Property card;
    public TextMeshProUGUI cost;
    public TextMeshProUGUI volumeText;
    public Image TierJem;
    public Image Sprite;
    CardEscape ui;

    public void SetUp(Property card, CardEscape ui)
    {
        this.card = card;
        name.text = LocalizationManager.GetLocalizedText(card.Name);
        cost.text = card.Cost.ToString();


        if (!card.isPackable)
        {
            volumeText.text = "X";
        }
        else
        {
            volumeText.text = card.volume.ToString();
        }


        TierJem.sprite = card.TierJem;
        Sprite.sprite = card.sprite;
        this.ui = ui;
        gameObject.SetActive(true);
    }

    public void SetOff()
    {
        gameObject.SetActive(false);
    }

    public void OnClick()
    {
        ui.Check = false;
        LoadOutManager.Instance.enterM.UnPack(card);
        //LoadOutManager.Instance.enterM.cardPanelManager.PanelSetoff(this);
    }
}
