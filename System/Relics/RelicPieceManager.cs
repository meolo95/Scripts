using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class RelicPieceManager
{
    public Relics equippedRelic;
    public Structure caster;

    public Image relicIcon;

    public GameObject relicFrame;

    public void SetRelicIcon()
    {
        relicIcon.gameObject.SetActive(true);
        relicIcon.sprite = equippedRelic.sprite;
        relicFrame.SetActive(true);
    }


    public void Setup(Structure caster)
    {
        this.caster = caster;
    }

    public bool IsEquipped()
    {
        if (equippedRelic == null)
        {
            return false;
        }
        return true;
    }

    public void Equip(Relics relic)
    {
        equippedRelic = relic;
        equippedRelic.SetUp(caster);
        SetRelicIcon();
    }

    public void UnEquip()
    {
        if (equippedRelic != null)
        {
            equippedRelic.SetOff();
        }
        equippedRelic = null;
        relicIcon.gameObject.SetActive(false);
        relicFrame.SetActive(false);
    }

    public void RelicOn()
    {
        if (equippedRelic != null)
        {
            equippedRelic.SetUp(caster);
        }
    }

    public void RelicOff()
    {
        if (equippedRelic != null)
        {
            equippedRelic.SetOff();
        }
    }
}
