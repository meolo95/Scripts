using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class SpecificEvent : MonoBehaviour
{
    public static SpecificEvent Instance;

    public UIBasic EventPanel;

    [SerializeField] new TextMeshProUGUI name;
    [SerializeField] Image eventImage;
    [SerializeField] TextMeshProUGUI description;

    public TextTyping descriptionTyping;

    [SerializeField] TextMeshProUGUI eventNumber;

    [SerializeField] TextMeshProUGUI[] buttonTexts;

    [SerializeField] EventButton[] buttons;

    [SerializeField] Image[] buttonImage;

    public EventScript eventScript;
    public EventScript[] NextScripts;
    public EventScript[] FalseScripts;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }



    public void AIGenerate(EventScript eventData)
    {
       
    }



    public void OpenPanel()
    {
        Opening();
    }

    Sequence openSequence;

    void Opening()
    {
        openSequence = DOTween.Sequence();
        openSequence.AppendCallback(() => IngameUIManager.Instance.FrontBFade(true, 0.5f));
        openSequence.AppendInterval(0.6f);
        openSequence.AppendCallback(() => IngameUIManager.Instance.MapClose(0f));
        openSequence.AppendCallback(() => IngameUIManager.Instance.TwoBackManu(true, 0f));
        openSequence.AppendCallback(() => IngameUIManager.Instance.FrontBFade(false, 0.5f));
        openSequence.AppendInterval(0.5f);
        EventPanel.Open(0f, 0f, 1f);
        

    }

    Sequence sequence;
    public UIBasic SubjectPanel;
    public UIBasic DescriptionPanel;
    public UIBasic EventImage;
    public void PanelAnimation(Sprite eventImage, float delay, float secDelay, bool isImageChange = false)
    {
        sequence = DOTween.Sequence();
        sequence.AppendInterval(delay);
        if (isImageChange)
        {
            sequence.AppendCallback(() => EventImage.Close(-250f, 0f, 0.3f));
            sequence.AppendInterval(0.3f);

        }

        sequence.AppendCallback(() => this.eventImage.sprite = eventImage);

        sequence.AppendCallback(() => EventImage.Open(250f, 0f, 0.4f));
        sequence.AppendCallback(() => OpeningActive());
        sequence.AppendInterval(secDelay);
        sequence.AppendCallback(() => SubjectPanel.Open(0f, 250f, 0.4f));
        sequence.AppendInterval(secDelay);
        sequence.AppendCallback(() => DescriptionPanel.Open(-350f, 0f, 0.4f));
        sequence.AppendInterval(secDelay);
        sequence.AppendCallback(() => descriptionTyping.Typing(0f));
        sequence.AppendInterval(0.7f);
        sequence.AppendCallback(() => OpenButton());
    }



    public void SetUp(EventScript eventScript, float delay = 0f, float secDelay = 0.3f)
    {
        this.eventScript = eventScript;
        NextScripts = eventScript.NextEvents;
        FalseScripts = eventScript.FalseEvents;
        name.text = LocalizationManager.GetLocalizedText(eventScript.Name);
        eventNumber.text = eventScript.EventNumber.ToString();

        string parsingDescription = LocalizationManager.GetLocalizedText(eventScript.Description);
        parsingDescription = SetQuot(parsingDescription);
        parsingDescription = TextParsing.ColorParsing(parsingDescription);
        descriptionTyping.Setup(parsingDescription);
        //AIGenerate(eventScript);

        IsAfterBattle = false;
        IsAfterMap = true;
        PanelAnimation(eventScript.Sprite, delay, secDelay, eventScript.imageChange);

    }

    public string SetQuot(string description)
    {
        string result = description;

        result = result.Replace("#", "\"");

        return result;
    }

    bool[] IsButtonActive;

    public void OpenButton()
    {
        for (int i = 0; i < 4; i++)
        {
            if (LocalizationManager.GetLocalizedText(eventScript.GetButtonDescriptionKey(i)) == "[MISSING]")
            {
                continue;
            }

            buttons[i].SetActive(true);
            buttonTexts[i].text = LocalizationManager.GetLocalizedText(eventScript.GetButtonDescriptionKey(i));
            buttons[i].ContentNull();

            buttons[i].SetBlack(true);
        }
        

        if (eventScript.ButtonSprite != null)
        {
            for (int i = 0; i < eventScript.ButtonSprite.Length; i++)
            {
                buttonImage[i].sprite = eventScript.ButtonSprite[i];
            }
        }

        string[] tempContent = new string[4];


        Pair<BasicEvent, int>[][] eventGroups = new Pair<BasicEvent, int>[][]
            {
                eventScript.Events1,
                eventScript.Events2,
                eventScript.Events3,
                eventScript.Events4
            };


        int addCount = 0;

        for (int i = 0; i < 4; i++)
        {
            if (LocalizationManager.GetLocalizedText(eventScript.GetAddDescriptionKey(i)) == "[MISSING]")
            {
                continue;
            }
            addCount++;

            string tempString = LocalizationManager.GetLocalizedText(eventScript.GetAddDescriptionKey(i));
            tempContent[i] = SetEventText(tempString, eventGroups[i], eventGroups[i].Length);
        }




        foreach (var events in eventScript.Events1)
        {

            if (!events.Key.If())
            {
                buttons[0].SetBlack(false);
                break;
            }

            if (!events.Key.If(events.Value))
            {
                buttons[0].SetBlack(false);
                break;
            }

            if (!events.Key.If(events.Value, PlayerManager.Instance.pStructure))
            {
                buttons[0].SetBlack(false);
                break;
            }
        }


        foreach (var events in eventScript.Events2)
        {

            if (!events.Key.If())
            {
                buttons[1].SetBlack(false);
                break;
            }
            if (!events.Key.If(events.Value))
            {
                buttons[1].SetBlack(false);
                break;
            }
            if (!events.Key.If(events.Value, PlayerManager.Instance.pStructure))
            {
                buttons[1].SetBlack(false);
                break;
            }
        }



        foreach (var events in eventScript.Events3)
        {

            if (!events.Key.If())
            {
                buttons[2].SetBlack(false);
                break;
            }
            if (!events.Key.If(events.Value))
            {
                buttons[2].SetBlack(false);
                break;
            }
            if (!events.Key.If(events.Value, PlayerManager.Instance.pStructure))
            {
                buttons[2].SetBlack(false);
                break;
            }
        }



        foreach (var events in eventScript.Events4)
        {

            if (!events.Key.If())
            {
                buttons[3].SetBlack(false);
                break;
            }
            if (!events.Key.If(events.Value))
            {
                buttons[3].SetBlack(false);
                break;
            }
            if (!events.Key.If(events.Value, PlayerManager.Instance.pStructure))
            {
                buttons[3].SetBlack(false);
                break;
            }
        }


        
            for (int i = 0; i < addCount; i++)
            {
                List<Property> properties = new List<Property>();
                List<Relics> relics = new List<Relics>();
                List<EnemyProperty> enemies = new List<EnemyProperty>();
                List<TooltipContent> addTooltips = new List<TooltipContent>();

                Pair<BasicEvent, int>[] tempPair = null;
                switch (i)
                {
                    case 0: tempPair = eventScript.Events1;
                        break;
                    case 1: tempPair = eventScript.Events2;
                        break;
                    case 2: tempPair = eventScript.Events3;
                        break;
                    case 3: tempPair = eventScript.Events4;
                        break;

                }
                

                foreach (var events in tempPair)
                {
                    var card = events.Key.ReturnCard();
                    
                    if (card != null)
                    {
                        properties.Add(card);
                    }

                    var relic = events.Key.ReturnRelic();

                    if (relic != null)
                    {
                        relics.Add(relic);
                    }

                    var enemy = events.Key.ReturnEnemy();

                    if (enemy != null)
                    {
                        enemies.Add(enemy);
                    }

                    var addTooltip = events.Key.ReturnTooltip();

                    if (addTooltip != null)
                    {
                        addTooltips.Add(addTooltip);
                    }
                }

                buttons[i].SetContent(tempContent[i], properties, relics, enemies, addTooltips);

            }
        


    }

    public void SkipText()
    {
        descriptionTyping.ShowAll();
    }

    public void EventOver()
    {
        for (int i = 0; i < 4; i++)
        {
            buttons[i].SetActive(false);
        }
    }

    public bool IsAfterBattle;
    public bool IsAfterMap;

    public void ClosePanel()
    {
        if (!IsAfterBattle)
        {
            DescriptionPanel.Close(-300f, 0f, 0.5f);
            SubjectPanel.Close(0f, 300f, 0.5f);
            EventImage.Close(300f, 0f, 0.5f);

            EventPanel.Close(0f, 0f, 1f);
            AudioManager.Instance.BgmBack();
            IngameUIManager.Instance.TwoBackManu(false, 1f);
            StageManager.Instance.NodeSetClick(true);

            if (IsAfterMap)
            {
                IngameUIManager.Instance.MapOpen();
            }

            SaveSystem.Instance.SaveGame();
        }
        else
        {
            DescriptionPanel.Close(-300f, 0f, 0.5f);
            SubjectPanel.Close(0f, 300f, 0.5f);
            EventImage.Close(300f, 0f, 0.5f);

            EventPanel.Close(0f, 0f, 1f);

            IngameUIManager.Instance.TwoBackManu(false, 1f);
        }

        

    }


    public void OpeningActive()
    {
        foreach (var events in eventScript.OpeningEvent)
        {
            if (!events.Key.Activate())
            {
                break;
            }
            if (!events.Key.Activate(events.Value))
            {
                break;
            }
            if (!events.Key.Activate(events.Value, PlayerManager.Instance.pStructure))
            {
                break;
            }
        }
    }


    public void OnButton1()
    {
        if (!buttons[0].IsActive)
        {
            return;
        }

        bool check = true;

        foreach (var events in eventScript.Events1)
        {
            if (!events.Key.Activate())
            {
                check = false;
                break;
            }
            if (!events.Key.Activate(events.Value))
            {
                check = false;
                break;
            }
            if (!events.Key.Activate(events.Value, PlayerManager.Instance.pStructure))
            {
                check = false;
                break;
            }
        }
        if (check)
        {
            NextEventActive(0);
        }
        else
        {
            FalseEventActive(0);
        }
    }
    public void OnButton2()
    {
        if (!buttons[1].IsActive)
        {
            return;
        }

        bool check = true;

        foreach (var events in eventScript.Events2)
        {
            if (!events.Key.Activate())
            {
                check = false;
                break;
            }
            if (!events.Key.Activate(events.Value))
            {
                check = false;
                break;
            }
            if (!events.Key.Activate(events.Value, PlayerManager.Instance.pStructure))
            {
                check = false;
                break;
            }
        }
        if (check)
        {
            NextEventActive(1);
        }
        else
        {
            FalseEventActive(1);
        }
    }
    public void OnButton3()
    {
        if (!buttons[2].IsActive)
        {
            return;
        }

        bool check = true;

        foreach (var events in eventScript.Events3)
        {
            if (!events.Key.Activate())
            {
                check = false;
                break;
            }
            if (!events.Key.Activate(events.Value))
            {
                check = false;
                break;
            }
            if (!events.Key.Activate(events.Value, PlayerManager.Instance.pStructure))
            {
                check = false;
                break;
            }
        }
        if (check)
        {
            NextEventActive(2);
        }
        else
        {
            FalseEventActive(2);
        }
    }
    public void OnButton4()
    {
        if (!buttons[3].IsActive)
        {
            return;
        }

        bool check = true;

        foreach (var events in eventScript.Events4)
        {
            if (!events.Key.Activate())
            {
                check = false;
                break;
            }
            if (!events.Key.Activate(events.Value))
            {
                check = false;
                break;
            }
            if (!events.Key.Activate(events.Value, PlayerManager.Instance.pStructure))
            {
                check = false;
                break;
            }
        }
        if (check)
        {
            NextEventActive(3);
        }
        else
        {
            FalseEventActive(3);
        }
    }

    public void NextEventActive(int input)
    {
        EventOver();
        if (NextScripts.Length > input)
        {
            SetUp(NextScripts[input], 0.4f, 0f);
        }
        else
        {
            ClosePanel();
        }
    }

    public void FalseEventActive(int input)
    {
        EventOver();
        if (FalseScripts.Length > input)
        {
            SetUp(FalseScripts[input], 0.4f, 0f);
        }
        else
        {
            ClosePanel();
        }
    }


    public string SetEventText(string description, Pair<BasicEvent, int>[] events, int Length)
    {
        string result = description;


        for (int i = 0; i < Length; i++)
        {
            result = result.Replace("{eventText" + i + "}", events[i].Key.Setup(events[i].Value));

        }

        return result;
    }

}
