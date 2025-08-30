using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class EventButton : MonoBehaviour
{
    public Image buttonImage;

    public bool IsActive;

    public TextMeshProUGUI description;

    public TooltipGetter tooltipMaker;

    public UIBasic uiBasic;

    public GameObject lockPanel;

    public GameObject Layout;


    public void ClickSound()
    {
        AudioManager.Instance.Play("EventButtonClick");
    }


    public void SetActive(bool check)
    {
        Layout.SetActive(check);
        if (check)
        {
            float y = Utils.GetRandomFloat(-100f, -300f);
            uiBasic.Open(0f, y, 0.5f);
        }
        else
        {
            uiBasic.Close(0f, -200f, 0.5f);
        }
    }

    public void SetBlack(bool check)
    {
        if (check)
        {
            //buttonImage.color = Color.white;
            //buttonImage.enabled = true;
            lockPanel.SetActive(false);
            IsActive = true;
        }
        else
        {
            //buttonImage.color = Color.gray;
            //buttonImage.enabled = false;
            lockPanel.SetActive(true);
            IsActive = false;
        }
    }

    public void SetContent(string description, List<Property> properties, List<Relics> relics, List<EnemyProperty> enemies, List<TooltipContent> addTooltips = null)
    {
        this.description.text = TextParsing.ColorParsing(TextParsing.ColorParsing(TextParsing.ColorParsing(description, "[", "]", Color.red), "(", ")", Color.green), "+", "+", Color.yellow);
        //tooltipMaker.description = description;
        tooltipMaker.Setup(properties, relics, enemies, addTooltips);
    }

    public void ContentNull()
    {
        description.text = "";
        //tooltipMaker.description = "";
        tooltipMaker.Setoff();
    }

}
