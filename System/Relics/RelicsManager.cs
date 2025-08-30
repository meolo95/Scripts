using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;

public class RelicsManager : MonoBehaviour
{
    public static RelicsManager Instance = null;

    [SerializeField] RelicsUI[] relicsUI;
    public event Action OnStackChanged;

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
    private RelicsList _relicsList;
    public RelicsList relicsList => _relicsList ??= AddressableManager.Instance.GetCached<RelicsList>("RelicList");

    public List<Relics> relicsPot = new List<Relics>();

    public List<Relics> relics = new List<Relics>();

    public UIToolTipHandle relicIcon;

    public RelicInventory relicInven;
    public RelicEquiper equiper;


    int relicCount;
    int maxCount = 0;
    int addMax = 0;

    public int AddMax
    {
        get
        {
            return addMax;
        }
    }
    int RelicCount
    {
        get
        {
            return relicCount;
        }
        set
        {
            relicCount = value;
            countText.text = relicCount.ToString();
            SetTooltip();
            SetAlarm();
        }
    }
    int MaxRelicCount
    {
        get
        {
            return maxCount + addMax;
        }
        set
        {
            maxCount = value;
            SetTooltip();
            SetAlarm();

            

        }
    }

    public List<int> DuplicationActiveKeys = new List<int>();
    public void AddMaxRelicCount(int input, int activeKey)
    {
        if (DuplicationActiveKeys.Contains(activeKey))
        {
            return;
        }

        addMax += input;
        UIOpen(MaxRelicCount);
        //SetOutline(true);
        DuplicationActiveKeys.Add(input);

        SetTooltip();
        SetAlarm();
    }

    public void SetMaxRelicCount(int input)
    {
        addMax = input;
    }

    public TextMeshProUGUI countText;
    public TextMeshProUGUI maxCountText;


    public void EquiperOpen()
    {
        equiper.Open();
    }

    public void Set()
    {
        relicsPot.Clear();
        RelicCount = 0;
        //MaxRelicCount = 0;

        foreach (var relic in relicsList.relics)
        {
            if (!relic.isEvent)
            {
                if (relic.unLock <= LoadOutManager.Instance.progresser.GetUnlockLevel())
                {
                    relicsPot.Add(relic);
                }
            }
        }

        relicInven.Setup();
        equiper.Setup(this, relicInven);
    }

    public void LevelUp(int level)
    {
        MaxRelicCount = level;
        UIOpen(MaxRelicCount);
        //SetOutline(true);
    }

    public void RemoveFromPot(int number)
    {
        StageManager.Instance.selector.RelicSet(number);
        relicsPot.RemoveAll(relic => relic.relicNumber == number);
    }

    public void AddToPot(Relics relic)
    {
        StageManager.Instance.selector.RelicIn(relic);
        relicsPot.Add(relic);

    }

    public Relics RandomOwnRelics()
    {
        Relics temp = relicInven.holdingRelics[Utils.GetRandomIndex(0, relicInven.holdingRelics.Count)];

        return temp;
    }


    public Relics RandomRelic()
    {
        Relics temp = relicsPot[Utils.GetRandomIndex(0, relicsPot.Count)];

        return temp;
    }

    public Relics RandomRelic(int tier)
    {
        List<Relics> tempList = new List<Relics>();

        foreach (var relic in relicsPot)
        {
            if (relic.Tier <= tier)
            {
                tempList.Add(relic);
            }
        }
        if (tempList.Count == 0)
        {
            return RandomRelic();
        }

        Relics temp = tempList[Utils.GetRandomIndex(0, tempList.Count)];

        return temp;
    }

    public Relics RelicByNumber(int number)
    {
        foreach (var relic in relicsPot)
        {
            if (relic.relicNumber == number)
            {
                return relic;
            }
        }

        return relicsPot[0];
    }
    public Relics RelicByNumberFromAll(int number)
    {
        foreach (var relic in relicsList.relics)
        {
            if (relic.relicNumber == number)
            {
                return relic;
            }
        }

        return relicsPot[0];
    }

    public bool IsEmpty()
    {
        if (relics.Count < MaxRelicCount)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool IsEquiped(Relics relic)
    {
        if (relics.Contains(relic))
        {
            return true;
        }

        return false;
    }

    public bool IsEquiped(int relicNumber)
    {
        return relics.Any(r => r.relicNumber == relicNumber);
    }


    public EnemyStructure currentCaster;

    public bool SetCaster(EnemyProperty caster)
    {
        if (caster != null)
        {
            currentCaster = PlayerManager.Instance.GetStructure(caster);
            return true;
        }
        else
        {
            currentCaster = null;
            return false;
        }
    }

    public void EquipMerc(Relics relic)
    {
        Lose(relic);

        PieceEquip(relic, currentCaster);
        
    }



    public Structure OnOffRelic(Relics relic)
    {

        if (relics.Contains(relic))
        {
            UnUse(relic);
            return null;
        }
        else
        {
            if (IsEmpty())
            {
                Use(relic);
                return PlayerManager.Instance.pStructure;
            }
            else
            {
                return null;
            }
        }
    }

    public void Use(Relics relic)
    {
        

        relics.Add(relic);
        relic.SetUp(PlayerManager.Instance.pStructure);

        RelicsUI temp = SurplusUI();
        temp.SetUp(relic);
        temp.Activate();
        SetAlarm();
    }

    public void UnUse(Relics relic)
    {
        if (relics.Contains(relic))
        {
            relics.Remove(relic);
            relic.SetOff();

            RelicsUI relicUI = GetUI(relic);
            relicUI.UnRegister();
            relicUI.DeActivate();
            SetAlarm();
        }
    }

    public RectTransform iconRect;

    public void Get(Relics relic, bool isAutoEquip = true, bool isEquip = false, int settedStack = 0)
    {
        StageManager.Instance.recorder.collectedRelics++;
        
        if (!relic.isDublicable)
        {
            RemoveFromPot(relic.relicNumber);
        }

        

        RelicCount++;

        Relics newrelic = Instantiate(relic);

        newrelic.BasicSetup(PlayerManager.Instance.pStructure, settedStack);

        relicInven.Get(newrelic);

        Vector3 startPos = CameraOrt.Instance.ResolutionConverter(Utils.RandomPos(new Vector3(920f, 0f, 0f), 300f, 0f));


        ActionQueueManager.Instance.EnqueueEmpty(0.1f);
        //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => UIEffectManager.Instance.VFXPull("UITrail02", startPos, Utils.RectToWorld(iconRect), 1f), 1f);
        //ActionQueueManager.Instance.EnqueueVoidAction(() => UIEffectManager.Instance.VFXPull("UISparkle", Utils.RectToWorld(iconRect), 3f));

        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => UIEffectManager.Instance.VFXPull("UITrail02", startPos, iconRect.position, 1f), 1f);

        if (!newrelic.isSign)
        {
            ActionQueueManager.Instance.EnqueueVoidAction(() => IngameUIManager.Instance.RelicsInvenOpenOnly());
        }


        ActionQueueManager.Instance.EnqueueVoidAction(() => UIEffectManager.Instance.VFXPull("UISparkle", iconRect.position, 3f));

        //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => temp.Activate(), 0.1f);



        if (!isAutoEquip)
        {
            if (isEquip)
            {
                relicInven.GetUI(newrelic).Click();
            }
            else
            {

            }
            return;
        }
        else
        {
            newrelic.Get();
        }


        if (PlayerPrefs.GetInt("AutoRelicUse", 1) == 1)
        {
            relicInven.GetUI(newrelic).Click();
            //OnOffRelic(newrelic);
        }
    }

    public void Lose(Relics relic)
    {
        //StageManager.Instance.selector.RelicSet(relic);
        //relicsPot.Add(relic);

        UnUse(relic);
        relicInven.Delete(relic);

        if (!relic.isDublicable)
        {
            AddToPot(relic);
        }
        RelicCount--;
        ActionQueueManager.Instance.EnqueueVoidAction(() => UIEffectManager.Instance.VFXPull("RelicExplosion", iconRect.position, 5f));
    }



    public void SetUp(PlayerStructure player)
    {
        foreach (var relic in relics)
        {
            //relic.SetUp(player);
        }
    }

    public void UIOpen(int level)
    {
        int count = level;
        for (int i = 0; i < count; i++)
        {
            relicsUI[i].gameObject.SetActive(true);
        }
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

    public void Uiup()
    {
        OnStackChanged?.Invoke();
    }

    public GameObject alarmMark;
    public GameObject outlineEffect;
    public void SetAlarm()
    {
        bool hasEmptySlot = MaxRelicCount > relics.Count;
        bool hasUnEquippedRelic = relicInven.holdingRelics.Count > relics.Count;

        if (hasEmptySlot && hasUnEquippedRelic)
        {
            alarmMark.SetActive(true);
        }
        else
        {
            alarmMark.SetActive(false);
        }
    }

    public void SetOutline(bool check)
    {
        if (check)
        {
            if (relicInven.holdingRelics.Count - relics.Count > 0)
            {
                outlineEffect.SetActive(true);
            }
            else
            {
                outlineEffect.SetActive(false);
            }
        }
        else
        {
            outlineEffect.SetActive(false);
        }
        
    }

    void SetTooltip()
    {
        TooltipContent tooltip = new TooltipContent();
        tooltip.header = LocalizationManager.GetLocalizedText("RelicLimit-Header");

        // content ¼³Á¤
        string relicTooltipTemplate = LocalizationManager.GetLocalizedText("RelicLimit-Description");
        tooltip.content = string.Format(relicTooltipTemplate,
                                        TextParsing.Coloring(RelicCount.ToString(), Color.yellow),
                                        TextParsing.Coloring(MaxRelicCount.ToString(), Color.yellow));


        relicIcon.SetAddTooltip(tooltip);
    }




    #region Piece


    //public List<Relics> pieceRelics = new List<Relics>();

    public Dictionary<Relics, EnemyStructure> pieceRelics = new Dictionary<Relics, EnemyStructure>();

    public void PieceEquip(Relics relic, EnemyStructure caster)
    {
        pieceRelics.Add(relic, caster);
        caster.Equip(relic);
        PlayerManager.Instance.alliesPanel.GetUI(caster.property).SetRelic(relic);



    }

    public void PieceEquip(int number, EnemyStructure caster)
    {
        Relics relic = relicsList.GetRelicById(number);
        pieceRelics.Add(relic, caster);
        caster.Equip(relic);
        PlayerManager.Instance.alliesPanel.GetUI(caster.property).SetRelic(relic);
    }

    public void PieceUnEquip(Relics relic, EnemyStructure caster)
    {
        pieceRelics[relic].UnEquip();
        pieceRelics.Remove(relic);


        PlayerManager.Instance.alliesPanel.GetUI(caster.property).SetRelic(null);
    }




    #endregion
}

