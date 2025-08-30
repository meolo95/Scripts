using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RelicsPanel : RelicsEscape
{
    public TextMeshProUGUI title;
    public TextMeshProUGUI content;

    


    public override void SetUp(Relics relic)
    {
        if (relic == null)
        {
            Debug.Log("RelicNull!");
        }

        base.SetUp(relic);
        title.text = LocalizationManager.GetLocalizedText(relic.Name);
        content.text = relic.GetDescription();
    }

    private void Update()
    {
    }

}
