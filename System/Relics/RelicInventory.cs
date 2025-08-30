using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RelicInventory : MonoBehaviour, IClickHandler
{

    public List<Relics> holdingRelics = new List<Relics>();

    RelicInvenUI[] relicsUI;

    public Show relicSlots;

    [SerializeField] private int expandStepCount = 5;

    public SliderScrollConnector invenSlider;

    public bool HandleClickUI(Relics relic, RelicInvenUI ui)
    {
        Structure temp = RelicsManager.Instance.OnOffRelic(relic);

        if (temp == null)
        {
            //ui.OffPortrait();
            return false;
        }
        else
        {
            //ui.SetPortrait(temp.portraitMaker.portrait);
            return true;
        }
    }

    public void Setup()
    {
        relicsUI = relicSlots.GetComponents<RelicInvenUI>();

        foreach (var relic in relicsUI)
        {
            relic.HandlerSetup(this);
        }

    }

    public void Get(Relics relic)
    {
        if (holdingRelics.Count >= relicsUI.Length)
        {
            // 현재 개수 + 추가할 만큼 확보
            relicSlots.EnsureCount(relicsUI.Length + expandStepCount);
            //relicsUI = relicSlots.GetComponents<RelicsUI>();

            Setup();
        }

        holdingRelics.Add(relic);
        RelicsUI temp = SurplusUI();
        temp.SetUp(relic);
        temp.Activate();

        if (relicsUI.Length > 28)
        {
            invenSlider.Turn(true);
        }

    }
    public void Delete(Relics relic)
    {
        holdingRelics.Remove(relic);
        RelicsUI temp = GetUI(relic);
        temp.Check = false;
        temp.UnRegister();
        temp.DeActivate();

    }

    public RelicsUI SurplusUI()
    {
        for (int i = 0; i < relicsUI.Length; i++)
        {
            if (!relicsUI[i].isUsing)
            {
                return relicsUI[i];
            }
        }
        return null;
    }

    public RelicsUI GetUI(Relics relic)
    {
        for (int i = 0; i < relicsUI.Length; i++)
        {
            if (relicsUI[i].relics == relic)
            {
                return relicsUI[i];
            }
        }
        return null;
    }

}

