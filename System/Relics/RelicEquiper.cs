using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

public class RelicEquiper : MonoBehaviour, IClickHandler
{
    RelicInvenUI[] relicsUI;

    public Show relicSlots;


    public Show enemySlots;

    public Stack<EnemyInfo> UsingInfo = new Stack<EnemyInfo>();

    EnemyEscape[] enemies;


    RelicsManager RM;
    RelicInventory inven;


    Relics selectedRelic;
    EnemyProperty selectedProperty;

    public UIBasic RelicPanel;
    public UIBasic EnemyPanel;
    public UIBasic EquipButton;
    public UIBasic BG;
    public UIBasic Frames;
    public UIBasic Exit;
    public UIBasic Description;

    public RelicsInfo relicImage;
    public EnemyInfo enemyImage;

    

    public void Setup(RelicsManager rm, RelicInventory inven)
    {
        RM = rm;
        this.inven = inven;

        enemies = enemySlots.GetComponents<EnemyEscape>();
        foreach (var enemy in enemies)
        {
            enemy.HandlerSetup(this);
            enemy.ButtonActivate();
        }

        relicsUI = relicSlots.GetComponents<RelicInvenUI>();

        foreach (var relic in relicsUI)
        {
            relic.HandlerSetup(this);
        }
    }

    public void Setup()
    {
        enemies = enemySlots.GetComponents<EnemyEscape>();
        foreach (var enemy in enemies)
        {
            enemy.HandlerSetup(this);
        }

        relicsUI = relicSlots.GetComponents<RelicInvenUI>();

        foreach (var relic in relicsUI)
        {
            relic.HandlerSetup(this);
        }
    }


    public bool HandleClick(EnemyProperty enemy)
    {
        foreach (var enemys in enemies)
        {
            enemys.Check = false;
        }

        if (enemy == null)
        {
            selectedProperty = null;
            enemyImage.SetOff();
            return false;
        }

        enemyImage.SetUp(enemy);
        selectedProperty = enemy;
        WriteDownEnemy();
        return RelicsManager.Instance.SetCaster(enemy);
    }

    RelicInvenUI selectedUI;

    public bool HandleClickUI(Relics relic, RelicInvenUI ui)
    {
        //Structure temp = RelicsManager.Instance.EquipMerc(relic);

        if (selectedRelic == null)
        {
            selectedUI = ui;
            selectedRelic = relic;
            relicImage.SetUp(relic);
            WriteDownRelic();
            return true;
        }
        else
        {
            selectedUI.Check = false;
            selectedUI = ui;

            selectedRelic = relic;
            relicImage.SetUp(relic);

            WriteDownRelic();
            return true;
        }
    }

    Sequence sequence;
    public void PanelOpen()
    {
        IngameUIManager.Instance.RelicsInvenClose();
        IngameUIManager.Instance.AlliesClose();


        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        sequence = DOTween.Sequence();

        sequence.AppendCallback(() => BG.Open(0f, 0f, 0.3f));
        sequence.AppendInterval(0.3f);

        sequence.AppendCallback(() => EnemyPanel.Open(0f, 300f, 0.3f));
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => RelicPanel.Open(-450f, 0f, 0.3f));
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => Frames.Open(300f, 0f, 0.3f));
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => Exit.Open(-100f, 0f, 0.3f));
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => Description.Open(0f, -200f, 0.3f));

        sequence.AppendCallback(() => EquipButton.Open(200f, 0f, 0.3f));
    }

    public void Close()
    {

        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        sequence = DOTween.Sequence();

        sequence.AppendCallback(() => EnemyPanel.Close(0f, 300f, 0.3f));
        sequence.AppendCallback(() => RelicPanel.Close(-450f, 0f, 0.3f));
        sequence.AppendCallback(() => EquipButton.Close(200f, 0f, 0.3f));
        sequence.AppendCallback(() => BG.Close(0f, 0f, 0.3f));
        sequence.AppendCallback(() => Frames.Close(300f, 0f, 0.3f));
        sequence.AppendCallback(() => Exit.Close(-100f, 0f, 0.3f));
        sequence.AppendCallback(() => Description.Close(0f, -200f, 0.3f));
        sequence.AppendInterval(0.3f);
    }

    int expandStepCount = 4;
    public void Open()
    {
        Erase();
        relicImage.SetOff();
        enemyImage.SetOff();

        List<Relics> holdingRelics = inven.holdingRelics;
        List<Relics> temp = new List<Relics>();

        foreach (var holding in holdingRelics)
        {
            if (holding.isImprintable)
            {
                temp.Add(holding);
            }
        }

        if (temp.Count >= relicsUI.Length)
        {
            // 현재 개수 + 추가할 만큼 확보
            relicSlots.EnsureCount(relicsUI.Length + expandStepCount);
            //relicsUI = relicSlots.GetComponents<RelicsUI>();

            Setup();
        }

        foreach (var ui in relicsUI)
        {
            ui.DeActivate();
        }
        foreach (var enemy in enemies)
        {
            enemy.SetOff();
        }

        for (int i = 0; i < temp.Count; i++)
        {
            relicsUI[i].SetUp(temp[i]);
            relicsUI[i].UnRegister();
            relicsUI[i].Activate();
        }


        int count = 0;

        foreach (var merc in PlayerManager.Instance.fStructures)
        {
            enemies[count].SetUp(merc.property);
            enemies[count].SetRelic(merc.relicPieceInven.equippedRelic);
            count++;
        }

        PanelOpen();
    }


    public bool SetReady()
    {
        if (selectedProperty != null)
        {
            if (selectedRelic != null)
            {
                return true;
            }
        }

        return false;
    }


    public void Imprint()
    {
        if (SetReady())
        {
            selectedUI.Check = false;
            Close();

            RM.EquipMerc(selectedRelic);
            RelicsManager.Instance.SetCaster(null);


        }
    }

    public TextMeshProUGUI relicText;
    public TextMeshProUGUI enemyPresentRelicText;
    public Image equippedRelicImage;
    public void WriteDownRelic()
    {
        relicText.text = selectedRelic.GetTooltipDescription();

    }
    public void WriteDownEnemy()
    {

        if (PlayerManager.Instance.GetStructure(selectedProperty).IsEquipped())
        {
            Relics equippedRelic = PlayerManager.Instance.GetStructure(selectedProperty).relicPieceInven.equippedRelic;
            enemyPresentRelicText.text = equippedRelic.GetTooltipDescription();

            equippedRelicImage.gameObject.SetActive(true);
            equippedRelicImage.sprite = equippedRelic.sprite;
        }
        else
        {
            equippedRelicImage.gameObject.SetActive(false);
            enemyPresentRelicText.text = LocalizationManager.GetLocalizedText("EquippedRelic-Non");
        }
    }
    public void Erase()
    {
        relicText.text = "";
        enemyPresentRelicText.text = "";
        equippedRelicImage.gameObject.SetActive(false);
    }
}
