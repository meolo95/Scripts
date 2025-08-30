using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardPanelManager : Show
{
    public UIBasic panel;

    public Stack<CardPanel> CardPanelStack = new Stack<CardPanel>();



    public CardPanel[] cardPanel => GetComponents<CardPanel>(content.SlotObjects);

    public List<CardPanel> cardPanelList = new List<CardPanel>();

    public bool IsOn;

    public void PanelOn()
    {
        panel.Open(0f, 300f, 0.5f);
        IsOn = true;
    }
    public void PanelOff() 
    {
        panel.Close(0f, 300f, 0.5f);
        IsOn = false;
    }

    public void AwakeSetUp()
    {
        foreach (CardPanel panel in cardPanel)
        {
            CardPanelStack.Push(panel);
        }
    }

    public void PanelSetup(Property card, CardEscape ui)
    {
        if (CardPanelStack.Count == 0)
        {
            int currentCount = content.SlotObjects.Count;
            int newCount = currentCount + 10;

            // 슬롯 10개 증가
            EnsureCount(newCount);

            // 증가된 슬롯 중 새로 생긴 것들을 Stack에 추가
            var newPanels = GetComponents<CardPanel>(content.SlotObjects);
            for (int i = currentCount; i < newPanels.Length; i++)
            {
                CardPanelStack.Push(newPanels[i]);
            }
        }


        CardPanel temp = CardPanelStack.Pop();
        temp.SetUp(card, ui);
        cardPanelList.Add(temp);
    }

    public void PanelSetoff(CardPanel panel)
    {
        panel.SetOff();
        CardPanelStack.Push(panel);
        cardPanelList.Remove(panel);
    }

    public void PanelSetoff(Property card)
    {
        foreach (var panel in cardPanelList)
        {
            if (panel.card == card)
            {
                PanelSetoff(panel);
                break;
            }
        }
    }

    public void AllOff()
    {
        for (int i = cardPanelList.Count - 1; i >= 0; i--)
        {
            var panel = cardPanelList[i];
            PanelSetoff(panel);
        }


    }
}


[System.Serializable]
public class RelicPanelManager : Show
{
    public UIBasic panel;

    public Stack<RelicPanel> RelicPanelStack = new Stack<RelicPanel>();

    public RelicPanel[] relicPanel => GetComponents<RelicPanel>(content.SlotObjects);

    public List<RelicPanel> relicPanelList = new List<RelicPanel>();

    public bool IsOn;

    public void PanelOn()
    {
        panel.Open(0f, 300f, 0.5f);
        IsOn = true;
    }
    public void PanelOff()
    {
        panel.Close(0f, 300f, 0.5f);
        IsOn = false;
    }

    public void AwakeSetUp()
    {
        foreach (RelicPanel panel in relicPanel)
        {
            RelicPanelStack.Push(panel);
        }
    }

    public void PanelSetup(Relics relic, RelicsEscape ui)
    {
        if (RelicPanelStack.Count == 0)
        {
            int currentCount = content.SlotObjects.Count;
            int newCount = currentCount + 10;

            // 슬롯 10개 증가
            EnsureCount(newCount);

            // 증가된 슬롯 중 새로 생긴 것들을 Stack에 추가
            var newPanels = GetComponents<RelicPanel>(content.SlotObjects);
            for (int i = currentCount; i < newPanels.Length; i++)
            {
                RelicPanelStack.Push(newPanels[i]);
            }
        }

        RelicPanel temp = RelicPanelStack.Pop();
        temp.SetUp(relic, ui);
        relicPanelList.Add(temp);
    }

    public void PanelSetoff(RelicPanel panel)
    {
        panel.SetOff();
        RelicPanelStack.Push(panel);
        relicPanelList.Remove(panel);
    }

    public void PanelSetoff(Relics relic)
    {
        foreach (var panel in relicPanelList)
        {
            if (panel.relic == relic)
            {
                PanelSetoff(panel);
                break;
            }
        }
    }

    public void AllOff()
    {
        for (int i = relicPanelList.Count - 1; i >= 0; i--)
        {
            var panel = relicPanelList[i];
            PanelSetoff(panel);
        }
    }


}



[System.Serializable]
public class EnemyPanelManager : Show
{
    public UIBasic panel;

    public Stack<EnemyPanel> EnemyPanelStack = new Stack<EnemyPanel>();

    public EnemyPanel[] enemyPanel => GetComponents<EnemyPanel>(content.SlotObjects);

    public List<EnemyPanel> enemyPanelList = new List<EnemyPanel>();

    public bool IsOn;

    public void PanelOn()
    {
        panel.Open(0f, 300f, 0.5f);
        IsOn = true;
    }
    public void PanelOff()
    {
        panel.Close(0f, 300f, 0.5f);
        IsOn = false;
    }

    public void AwakeSetUp()
    {
        foreach (EnemyPanel panel in enemyPanel)
        {
            EnemyPanelStack.Push(panel);
        }
    }

    public void PanelSetup(EnemyProperty enemy, EnemyEscape ui)
    {
        if (EnemyPanelStack.Count == 0)
        {
            int currentCount = content.SlotObjects.Count;
            int newCount = currentCount + 10;

            // 슬롯 10개 증가
            EnsureCount(newCount);

            // 증가된 슬롯 중 새로 생긴 것들을 Stack에 추가
            var newPanels = GetComponents<EnemyPanel>(content.SlotObjects);
            for (int i = currentCount; i < newPanels.Length; i++)
            {
                EnemyPanelStack.Push(newPanels[i]);
            }
        }


        EnemyPanel temp = EnemyPanelStack.Pop();
        temp.SetUp(enemy, ui);
        enemyPanelList.Add(temp);
    }

    public void PanelSetoff(EnemyPanel panel)
    {
        panel.SetOff();
        EnemyPanelStack.Push(panel);
        enemyPanelList.Remove(panel);
    }

    public void PanelSetoff(EnemyProperty enemy)
    {
        foreach (var panel in enemyPanelList)
        {
            if (panel.enemy == enemy)
            {
                PanelSetoff(panel);
                break;
            }
        }
    }

    public void AllOff()
    {
        for (int i = enemyPanelList.Count - 1; i >= 0; i--)
        {
            var panel = enemyPanelList[i];
            PanelSetoff(panel);
        }
    }

}