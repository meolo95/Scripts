using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[System.Serializable]
public class Show
{
    [SerializeField] protected SlotContentSpawner content;

    public void EnsureCount(int count)
    {
        if (content == null)
        {
            Debug.LogError("[Show] SlotContentSpawner가 설정되지 않았습니다.");
            return;
        }

        content.EnsureCountSync(count);
    }


    protected T[] GetComponents<T>(List<GameObject> objects) where T : Component
    {
        var arr = new T[objects.Count];
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = objects[i].GetComponent<T>();
        }
        return arr;
    }

    public T[] GetComponents<T>() where T : Component
    {
        if (content == null)
        {
            Debug.LogError("SlotContentSpawner 'content'가 비어 있습니다.");
            return null;
        }

        var objects = content.SlotObjects;
        var arr = new T[objects.Count];
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = objects[i].GetComponent<T>();
        }
        return arr;
    }
}

[System.Serializable]
public class ShowCards : Show
{
    //[SerializeField] private SlotContentSpawner cardContent;

    private UIBasic[] _uiBasics;
    public UIBasic[] cards => GetComponents<UIBasic>(content.SlotObjects);

    private CardUI[] _cardUIs;
    public CardUI[] cardsUI => GetComponents<CardUI>(content.SlotObjects);


    public CardUI[] GetCardUIs(int count, bool isSetFalse = false)
    {
        content.EnsureCountSync(count);

        if (isSetFalse)
        {
            foreach (var card in cardsUI)
            {
                card.rectObject.Close(0f);
            }
        }

        return cardsUI;
    }

    public CardUI GetCardIndex(int index)
    {
        content.EnsureCountSync(index + 1);

        return cardsUI[index];
    }


    public void SetBlack(List<Property> blackList)
    {

        foreach (var card in cardsUI)
        {
            card.SetBlack(blackList);
        }
    }



    public void SetUp(List<Property> CardList, ClickType type = ClickType.None, bool isOpen = true)
    {
        content.EnsureCountSync(CardList.Count);

        //UnSet();
        SetOff();

        for (int i = 0; i < CardList.Count; i++)
        {
            //CardUI cardUI = Card[i].GetComponent<CardUI>();
            cardsUI[i].SetUp(CardList[i], false);

            cardsUI[i].clickType = type;

            cards[i].gameObject.SetActive(true);

            if (isOpen)
            {
                cardsUI[i].rectObject.Open(0f, -150f, 0.7f);
            }


            //cards[i].Open(0f, 0f, 0f);
            //cards[i].Open(0f, Utils.GetRandomFloat(0f, -300f), 1f, Ease.OutCirc);
            //Card[i].transform.SetParent(Content.transform);
        }

    }

    public void SetUp(Property[] CardList, ClickType type = ClickType.None)
    {
        content.EnsureCountSync(CardList.Length);

        //UnSet();
        SetOff();

        for (int i = 0; i < CardList.Length; i++)
        {
            //CardUI cardUI = Card[i].GetComponent<CardUI>();
            cardsUI[i].SetUp(CardList[i], false);

            cardsUI[i].clickType = type;

            cards[i].gameObject.SetActive(true);

            cardsUI[i].rectObject.Open(0f, -150f, 0.7f);

            //cards[i].Open(0f, 0f, 0f);
            //cards[i].Open(0f, Utils.GetRandomFloat(0f, -300f), 1f, Ease.OutCirc);
            //Card[i].transform.SetParent(Content.transform);
        }
    }

    public void SetUpTrueBlack(Property[] TrueCards, Property[] BlackCards, ClickType trueType = ClickType.None, ClickType blackType = ClickType.None)
    {
        content.EnsureCountSync(BlackCards.Length);
        SetOff(); // 모든 카드 UI 비활성화

        for (int i = 0; i < BlackCards.Length; i++)
        {
            var property = BlackCards[i];
            var ui = cardsUI[i];

            bool isUnlocked = TrueCards.Contains(property); // Property는 참조 비교 기반이라면 IEquatable 필요 없음

            ui.SetUp(property, false);
            ui.clickType = isUnlocked ? trueType : blackType;

            cards[i].gameObject.SetActive(true);
            ui.rectObject.Open(0f, -150f, 0.7f);

            if (isUnlocked)
            {
                ui.SetTrueFalse(true);
                // aa 처리 (획득한 카드)
                // TODO: 여기에 처리 로직 작성
            }
            else
            {
                ui.SetTrueFalse(false);
                // bb 처리 (미획득 카드)
                // TODO: 여기에 처리 로직 작성
            }
        }
    }

    public void SetOff()
    {
        Debug.Log("SetOffed");
        for (int i = 0; i < cardsUI.Length; i++)
        {
            cards[i].gameObject.SetActive(false);
            cardsUI[i].rectObject.Close(0f);
            //cards[i].gameObject.SetActive(false);
        }
    }


    public void AddSetup(ClickType type, int price = 0)
    {

        for (int i = 0; i < cardsUI.Length; i++)
        {
            cardsUI[i].clickType = type;
            cardsUI[i].deletePrice = price;
        }

    }

    public void AddSetup(AddType add, DeleteType delete)
    {
        for (int i = 0; i < cardsUI.Length; i++)
        {
            cardsUI[i].AddSetUp(add, delete);
        }
    }

    public void SetSize(float size)
    {
        for (int i = 0; i < cardsUI.Length; i++)
        {
            cardsUI[i].SetSize(size);
        }
    }

    public void Division(List<Property> CardList, ElementType type, ClickType clickType = ClickType.None)
    {
        List<Property> temp = CardList.Where(p => p.cardElemental == type).ToList();


        SetUp(temp, clickType);
    }

    public void Division(Property[] CardList, ElementType type, ClickType clickType)
    {
        List<Property> temp = CardList.Where(p => p.cardElemental == type).ToList();


        SetUp(temp, clickType);
    }


    public void ReSetup(List<Property>CardList, ClickType clickType = ClickType.None)
    {
        SetUp(CardList, clickType);
    }

    public void ReSetup(Property[] CardList, ClickType type)
    {
        SetUp(CardList, type);
    }

}


[System.Serializable]
public class ShowRelics : Show
{
    public RelicsInfo[] relicsUI => GetComponents<RelicsInfo>(content.SlotObjects);
    //public RelicsEscape[] relicsEsc => GetComponents<RelicsEscape>(content.SlotObjects);

    public void SetUp(List<Relics> RelicList, List<Relics> BalckList = null)
    {
        content.EnsureCountSync(RelicList.Count);

        //UnSet();
        SetOff();

        for (int i = 0; i < RelicList.Count; i++)
        {
            //CardUI cardUI = Card[i].GetComponent<CardUI>();
            relicsUI[i].SetUp(RelicList[i]);
            //cards[i].Open(0f, Utils.GetRandomFloat(0f, -300f), 1f, Ease.OutCirc);
            //Card[i].transform.SetParent(Content.transform);
        }

        if (BalckList != null)
        {
            SetBlack(BalckList);
        }
    }

    public void SetUp(Relics[] RelicList, List<Relics> BalckList = null)
    {
        content.EnsureCountSync(RelicList.Length);

        //UnSet();
        SetOff();

        for (int i = 0; i < RelicList.Length; i++)
        {
            //CardUI cardUI = Card[i].GetComponent<CardUI>();
            relicsUI[i].SetUp(RelicList[i]);
            //cards[i].Open(0f, Utils.GetRandomFloat(0f, -300f), 1f, Ease.OutCirc);
            //Card[i].transform.SetParent(Content.transform);
        }

        if (BalckList != null)
        {
            SetBlack(BalckList);
        }
    }

    

    public void SetHandler(List<Relics> RelicList, IClickHandler handler)
    {
        content.EnsureCountSync(RelicList.Count);
        SetDeactivate();
        for (int i = 0; i < RelicList.Count; i++)
        {
            //CardUI cardUI = Card[i].GetComponent<CardUI>();
            relicsUI[i].SetUp(RelicList[i]);
            relicsUI[i].HandlerSetup(handler);
            //cards[i].Open(0f, Utils.GetRandomFloat(0f, -300f), 1f, Ease.OutCirc);
            //Card[i].transform.SetParent(Content.transform);
        }

    }

    public void SetDeactivate()
    {
        for (int i = 0; i < relicsUI.Length; i++)
        {
            relicsUI[i].DeActivate();
            //cards[i].gameObject.SetActive(false);
        }
    }

    public void SetOff()
    {
        //Debug.Log("SetOffed");
        for (int i = 0; i < relicsUI.Length; i++)
        {
            relicsUI[i].gameObject.SetActive(false);
            //cards[i].gameObject.SetActive(false);
        }
    }

    public void SetBlack(List<Relics> BalckList)
    {
        foreach (var relic in relicsUI)
        {
            relic.SetBlack(BalckList);

        }
    }
}

[System.Serializable]
public class ShowEnemy : Show
{
    public EnemyInfo[] enemyUI => GetComponents<EnemyInfo>(content.SlotObjects);

    public void Setup(List<EnemyProperty> enemyList, List<EnemyProperty> BlackList = null)
    {
        content.EnsureCountSync(enemyList.Count);

        //UnSet();
        SetOff();

        for (int i = 0; i < enemyList.Count; i++)
        {
            //CardUI cardUI = Card[i].GetComponent<CardUI>();
            enemyUI[i].SetUp(enemyList[i]);
            //cards[i].Open(0f, Utils.GetRandomFloat(0f, -300f), 1f, Ease.OutCirc);
            //Card[i].transform.SetParent(Content.transform);
        }

        if (BlackList != null)
        {
            SetBlack(BlackList);
        }
    }

    public void Setup(EnemyProperty[] enemyList, List<EnemyProperty> BlackList = null)
    {
        content.EnsureCountSync(enemyList.Length);

        //UnSet();
        SetOff();

        for (int i = 0; i < enemyList.Length; i++)
        {
            //CardUI cardUI = Card[i].GetComponent<CardUI>();
            enemyUI[i].SetUp(enemyList[i]);
            //cards[i].Open(0f, Utils.GetRandomFloat(0f, -300f), 1f, Ease.OutCirc);
            //Card[i].transform.SetParent(Content.transform);
        }

        if (BlackList != null)
        {
            SetBlack(BlackList);
        }
    }

    public void SetOff()
    {
        Debug.Log("SetOffed");
        for (int i = 0; i < enemyUI.Length; i++)
        {
            enemyUI[i].gameObject.SetActive(false);
            //cards[i].gameObject.SetActive(false);
        }
    }

    public void SetBlack(List<EnemyProperty> BalckList)
    {
        foreach (var enemy in enemyUI)
        {
            enemy.SetBlack(BalckList);

        }
    }
}