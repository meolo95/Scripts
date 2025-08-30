using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class PlutoSystem
{
    [SerializeField] TextMeshProUGUI hadesCountText;
    [SerializeField] TextMeshProUGUI hadesCountText02;

    [SerializeField] TextMeshProUGUI mapWarning;
    [SerializeField] TextMeshProUGUI warningLevel;

    public AssassinEncounterTable AssassinEncounterTable => _assassinEncounterTable ??= AddressableManager.Instance.GetCached<AssassinEncounterTable>("AssassinEncounterTable");
    private AssassinEncounterTable _assassinEncounterTable;

    [SerializeField] EnemyList Assassins;
    FloorSystem floorSystem;

    public UIToolTipHandle mapIcon;

    bool isEncounter;

    int patience = 20;

    int plutocount;
    public int PlutoCount 
    { 
        get 
        {
            return plutocount; 
        } 
        set 
        {
            if (value > 40)
                value = 40;

            plutocount = value;
            hadesCountText.text = plutocount.ToString(); 
            hadesCountText02.text = plutocount.ToString();
            SetStageLevel();
            SetTooltip();
            SetWarning();
            
            StageManager.Instance.MapEyesOpen(plutocount);

            StageManager.Instance.Moneys.AddIncome(plutocount); 
        } 
    }

    public void SetWarning()
    {
        string temp = LocalizationManager.GetLocalizedText("DangerLevel0" + currentStageLevel);

        string tempString;
        if (currentStageLevel > 3)
        {
            tempString = string.Format(
                LocalizationManager.GetLocalizedText("NextStageCount"), plutocount, stageLimit[4]);
        }
        else
        {
            tempString = string.Format(
                LocalizationManager.GetLocalizedText("NextStageCount"), plutocount, stageLimit[currentStageLevel + 1]);
        }

        string tempString2 = string.Format(
            LocalizationManager.GetLocalizedText("DungeonDanger"), temp);

        mapWarning.text = tempString2;
        warningLevel.text = tempString;

    }

#if DEMO_BUILD
    int[] stageLimit = new int[5] { 0, 6, 12, 20, 32 };
#else
    int[] stageLimit = new int[5] { 0, 6, 12, 18, 24 };
#endif

    
    int currentStageLevel = 0;

    public int SetStageLevel()
    {
        if (PlutoCount >= stageLimit[4])
        {
            currentStageLevel = 4;
        }
        else if (PlutoCount >= stageLimit[3])
        {
            currentStageLevel = 3;
        }
        else if (PlutoCount >= stageLimit[2])
        {
            currentStageLevel = 2;
        }
        else if (PlutoCount >= stageLimit[1])
        {
            currentStageLevel = 1;
        }
        else if (PlutoCount >= stageLimit[0])
        {
            currentStageLevel = 0;
        }

        SetWarning();
        return currentStageLevel;
    }

    public void SetUp(FloorSystem floorSystem)
    {
        hadesCountText.text = plutocount.ToString();
        hadesCountText02.text = plutocount.ToString();
        this.floorSystem = floorSystem;

        SetWarning();
        SetTooltip();
    }

    public void PlutosPatience(int input)
    {
        patience = input;
    }

    public void CountPlus()
    {
        PlutoCount++;
        if (PlutoCount > 40)
        {
            PlutoCount = 40;
        }
    }

    public void CountPlus(int input)
    {
        PlutoCount += input;

        if (PlutoCount < 0)
        {
            PlutoCount = 0;
        }

        if (PlutoCount > 40)
        {
            PlutoCount = 40;
        }
    }


    public void NewStair()
    {
        //PlutoCount = 0;
    }

    float percent()
    {
        int index = PlutoCount - patience;
        if (index >= 0)
        {
            if (index > 9)
            {
                index = 9;
            }
            return AssassinEncounterTable.percent[index];
        }
        else
        {
            return 0;
        }
    }

    public bool Possiblility()
    {
        if (isEncounter)
        {
            isEncounter = false;
            return false;
        }

        return false;

        if (Utils.Random(percent()))
        {
            
            AssassinEncounter();
            return true;
        }

        isEncounter = false;
        return false;
    }

    void AssassinEncounter()
    {
        isEncounter = true;
        EnemyManager.Instance.BattleReady(Assassins.enemyProperties[floorSystem.FloorNumber].enemyGrids);
        TurnManager.Instance.AmbushStart();
    }



    void SetTooltip()
    {
        TooltipContent tempContent = new TooltipContent();

#if DEMO_BUILD
        string headerKey = "DemoAssasin-Header";
        string descKey = "DemoAssasin-Description";
#else
    string headerKey = "Assasin-Header";
    string descKey = "Assasin-Description";
#endif

        tempContent.header = LocalizationManager.GetLocalizedText(headerKey);

        string encounterChanceTemplate = LocalizationManager.GetLocalizedText(descKey);
        tempContent.content = string.Format(encounterChanceTemplate,
                                                TextParsing.Coloring(plutocount.ToString(), Color.yellow));

        mapIcon.SetAddTooltip(tempContent);
    }

}
