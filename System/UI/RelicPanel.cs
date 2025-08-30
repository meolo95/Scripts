using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RelicPanel : MonoBehaviour
{
    public new TextMeshProUGUI name;
    public Relics relic;
    public Image Sprite;
    public TextMeshProUGUI volumeText;
    public RelicsEscape ui;



    public void SetUp(Relics relic, RelicsEscape ui)
    {
        this.relic = relic;
        name.text = LocalizationManager.GetLocalizedText(relic.Name);

        if(!relic.isPackable)
        {
            volumeText.text = "X";
        }
        else
        {
            volumeText.text = relic.volume.ToString();

        }


        Sprite.sprite = relic.sprite;
        this.ui = ui;
        gameObject.SetActive(true);
    }

    public void SetOff()
    {
        gameObject.SetActive(false);
    }

    public void OnClick()
    {
        if (LoadOutManager.Instance.enterM.UnPack(relic))
        {
            ui.Check = false;
        }
    }
}
