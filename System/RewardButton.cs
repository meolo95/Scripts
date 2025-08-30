using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class RewardButton : RelicsPanel
{

    [SerializeField] Image rankImage;

    public override void SetUp(Relics relic)
    {
        base.SetUp(relic);
        rankImage.sprite = relic.tierGem;
    }

    public void SetOff()
    {
        gameObject.SetActive(false);
        deco.isSelected = false;
    }

    public void OnClick()
    {
        StageManager.Instance.selector.SelectRelic(this);
    }

}
