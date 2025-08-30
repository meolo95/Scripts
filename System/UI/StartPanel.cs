using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartPanel : MonoBehaviour
{
    public TextMeshProUGUI startGuide;

    public UIBasic savePanel;

    public GameObject[] stageSprite;

    public TextMeshProUGUI stage;
    public TextMeshProUGUI riskLevel;
    public TextMeshProUGUI gold;
    public TextMeshProUGUI time;
    public TextMeshProUGUI level;
    public TextMeshProUGUI currentHp;

    public GameObject[] heroPortraits;

    public UIBasic saveButton;
    public UIBasic newButton;

    public UIBasic newStartButton;

    public UIBasic newScripts;
    public UIBasic[] newStartPanels;

    public TextMeshProUGUI playerName;
    public TextMeshProUGUI playerDescription;
    public TextMeshProUGUI hp;
    public TextMeshProUGUI heroSkill;
    public TextMeshProUGUI heroSkillDescription;

    public TextMeshProUGUI savedDifficulty;

    public Image heroSkillIcon;

    public UIBasic herosPanel;

    public PlayerInfo playerInfo;

    public ButtonDeco[] heroDecos;

    public UIBasic difficultyPanel;
    public TextMeshProUGUI difficultyText;
    public TextMeshProUGUI difficultyDescription;

    public Locker[] heroLocker;

    public void SetDifficulty(int difficulty)
    {
        difficultyText.text = LocalizationManager.GetLocalizedText($"DifficultyText-{difficulty}");

        // 템플릿 로딩
        string template = LocalizationManager.GetLocalizedText("DifficultyDescription");

        // 색깔 텍스트 생성
        string coloredDifficulty = TextParsing.Coloring(LoadOutManager.Instance.enterM.loadOut.GetDifficultyBonus(difficulty).ToString() + "%", Utils.GetDifficultyColor(difficulty));

        // 포맷 후 적용
        difficultyDescription.text = string.Format(template, coloredDifficulty);
    }

    public void OpenSave(RunData data)
    {
        savePanel.Close(0f);
        herosPanel.Close(0f);

        foreach (var panel in newStartPanels)
        {
            panel.Close(0f);
        }

        foreach (var portrait in heroPortraits)
        {
            portrait.SetActive(false);
        }
        heroPortraits[data.stageSaveData.playerIndex].SetActive(true);

        startGuide.text = LocalizationManager.GetLocalizedText("SavedDataGuide");

        newScripts.Close(0f, 0f, 0f);

        saveButton.Close(0f, 0f, 0f);
        newButton.Close(0f, 0f, 0f);
        newStartButton.Close(0f);

        difficultyPanel.Close(0f);

        foreach (var sprite in stageSprite)
        {
            sprite.SetActive(false);
        }

        int floorTemp = data.stageSaveData.floor;

        if (floorTemp == 2)
        {
            floorTemp += 1;
        }

        if (floorTemp == 1)
        {
            floorTemp += data.stageSaveData.floorType;
        }

        stageSprite[floorTemp].SetActive(true);

        stage.text = LocalizationManager.GetLocalizedText($"FloorName-{floorTemp}F");


        riskLevel.text = LocalizationManager.GetLocalizedText("Assasin-Header") + " : " + data.stageSaveData.plutoCount.ToString();
        gold.text = LocalizationManager.GetLocalizedText("UIKeyword-026-Header") + " : " + data.stageSaveData.gold.ToString() + "G";
        time.text = LocalizationManager.GetLocalizedText("ResultTime") + " : " + FormatTime(data.runRecorder.playTime);

        savedDifficulty.text = LocalizationManager.GetLocalizedText("Difficulty") + " : " + TextParsing.Coloring(LocalizationManager.GetLocalizedText($"DifficultyText-{data.stageSaveData.difficulty}"), Utils.GetDifficultyColor(data.stageSaveData.difficulty));

        level.text = "Lv : " + data.stageSaveData.level.ToString();
        currentHp.text = data.playerData.hp.ToString();

        savePanel.Open(-300f, 0f, 0.5f);

        saveButton.Open(300f, 0f, 0.5f);
        newButton.Open(300f, 0f, 0.5f);
    }

    public void UpdateHeroLocks(int unlockLevel)
    {

        for (int i = 0; i < heroLocker.Length; i++)
        {
            // unlockLevel이 i보다 크면 잠금 해제(false), 아니면 잠금(true)
            bool shouldLock = unlockLevel <= i;
            heroLocker[i].SetLock(shouldLock);
        }
    }

    public void OpenNew(StartInfo startInfo, int unlockLevel, bool isTutorial = false)
    {
        savePanel.Close(-200f, 0f, 0.3f);

        herosPanel.Close(0f);

        startGuide.text = LocalizationManager.GetLocalizedText("NewPlayerSelect");
        newScripts.Close(0f, 0f, 0f);
        saveButton.Close(200f, 0f, 0.3f);
        newButton.Close(200f, 0f, 0.3f);
        newStartButton.Close(0f);
        difficultyPanel.Close(0f);

        //herosPanel.Close(0f);

        newScripts.Open(200f, 0f, 0.5f);


        if (!isTutorial)
        {

#if DEMO_BUILD
            //herosPanel.Open(0f, -200f, 0.5f);
#else
            herosPanel.Open(0f, -200f, 0.5f);
#endif

            difficultyPanel.Open(200f, 0f, 0.5f);
            SetDifficulty(startInfo.difficulty);
        }

        OpenCharacter(0);


        UpdateHeroLocks(unlockLevel);
        


        newStartButton.Open(300f, 0f, 0.5f);
    }



    public void OpenCharacter(int index)
    {


        switch(index)
        {
            case 0:
                AudioManager.Instance.Play("CharacterSound01");
                break;
            case 1:
                AudioManager.Instance.Play("CharacterSound02");
                break;
            case 2:
                AudioManager.Instance.Play("CharacterSound03");
                break;
        }

        

        foreach (var deco in heroDecos)
        {
            deco.SetSelected(false);
        }

        heroDecos[index].SetSelected(true);


        foreach (var panel in newStartPanels)
        {
            panel.Close(0f);
        }

        heroSkillIcon.sprite = playerInfo.playerNums[index].skillIcon;
        playerName.text = LocalizationManager.GetLocalizedText($"PlayerName-{index}");
        playerDescription.text = LocalizationManager.GetLocalizedText($"PlayerDescription-{index}");

        hp.text = playerInfo.playerNums[index].HP.ToString();

        string skillName = AddressableManager.Instance.GetCached<PropertySO>("HeroSkillSO").Property[index].Name;
        string skillDescription = AddressableManager.Instance.GetCached<PropertySO>("HeroSkillSO").Property[index].PrivateDescription;

        heroSkill.text = LocalizationManager.GetLocalizedText(skillName);



        string rawText = LocalizationManager.GetLocalizedText(skillDescription);
        int damageValue = 1;
        if (index == 1)
        {
            damageValue = 2;
        }
        else if (index == 2)
        {
            damageValue = 8;
        }
        heroSkillDescription.text = string.Format(rawText, damageValue);



        newStartPanels[index].Open(-300f, 0f, 0.5f);

    }


    private string FormatTime(float seconds)
    {
        int min = Mathf.FloorToInt(seconds / 60f);
        int sec = Mathf.FloorToInt(seconds % 60f);
        return $"{min} : {sec:D2}";
    }
}
