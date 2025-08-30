using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Windows;
using DG.Tweening;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance;

    public UIBasic EventPanel;


    [SerializeField] new TextMeshProUGUI name;
    [SerializeField] Image image;
    [SerializeField] TextMeshProUGUI description;

    public TextTyping descriptionTyping;

    [SerializeField] TextMeshProUGUI[] buttonTexts;

    [SerializeField] EventButton[] buttons;

    public EventScript eventScript;
    public EventScript[] NextScripts;
    public EventScript[] FalseScripts;

    public EventEffecter effect;

    public SpecificEvent specific;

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
    public void PanelAnimation(float delay, float secDelay, float openDelay = 0f)
    {
        sequence = DOTween.Sequence();

        sequence.AppendInterval(delay);
        sequence.AppendCallback(() => SubjectPanel.Open(0f, 250f, 0.5f));
        sequence.AppendInterval(secDelay);
        sequence.AppendCallback(() => DescriptionPanel.Open(-350f, 0f, 0.5f));
        sequence.AppendInterval(secDelay);
        sequence.AppendCallback(() => descriptionTyping.Typing(0f));
        sequence.AppendInterval(0.7f);
        sequence.AppendInterval(openDelay);
        sequence.AppendCallback(() => OpenButton());
    }



    public void SetUp(EventScript eventScript, float delay = 0f, float secDelay = 0.4f)
    {
        if (eventScript.isUsingImage)
        {
            specific.SetUp(eventScript);
            return;
        }

        this.eventScript = eventScript;
        NextScripts = eventScript.NextEvents;
        FalseScripts = eventScript.FalseEvents;
        name.text = eventScript.Name;
        image.sprite = eventScript.Sprite;

        string parsingDescription = TextParsing.ColorParsing(eventScript.Description);
        descriptionTyping.Setup(parsingDescription);
        IsAfterBattle = false;

        PanelAnimation(delay, secDelay);
        
    }

    bool[] IsButtonActive;

    public void OpenButton()
    {
        for (int i = 0; i < 3; i++)
        {
            buttons[i].SetActive(true);
            buttonTexts[i].text = eventScript.GetButtonDescriptionKey(i);
            buttons[i].ContentNull();
            
            buttons[i].SetBlack(true);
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

            if(!events.Key.If(events.Value))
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
            if (!events.Key.If(events.Value))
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
            if (!events.Key.If(events.Value))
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
            if (!events.Key.If(events.Value))
            {
                buttons[3].SetBlack(false);
                break;
            }
        }

    }
    
    public void EventOver()
    {
        for (int i = 0; i < 3; i++)
        {
            buttons[i].SetActive(false);
        }
    }

    public bool IsAfterBattle;

    public void ClosePanel()
    {
        if (!IsAfterBattle)
        {
            DescriptionPanel.Close(-300f, 0f, 0.5f);
            SubjectPanel.Close(0f, 300f, 0.5f);

            EventPanel.Close(0f, 0f, 1f);
            IngameUIManager.Instance.TwoBackManu(false, 1f);
            //IngameUIManager.Instance.MapOpen();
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
            if(!events.Key.Activate())
            {
                check = false;
                break;
            }
            if(!events.Key.Activate(events.Value))
            {
                check = false;
                break;
            }
            if(!events.Key.Activate(events.Value, PlayerManager.Instance.pStructure))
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
            SetUp(NextScripts[input], 0f, 0f);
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
            SetUp(FalseScripts[input], 0f, 0f);
        }
        else
        {
            //ClosePanel();
        }
    }




    public void SOn1()
    {
        specific.OnButton1();
    }
    public void SOn2()
    {
        specific.OnButton2();
    }

    public void SOn3()
    {
        specific.OnButton3();
    }

    public void SOn4()
    {
        specific.OnButton4();
    }
}
