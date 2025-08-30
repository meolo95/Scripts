using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public enum ETurn { Myturn, EnemyTurn, ChooseTurn, ReadyTurn, AlliesTurn, WaitTurn }
public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance;

    [SerializeField] Image button;
    [SerializeField] TextMeshProUGUI text;

    [SerializeField] GameObject overButton;
    [SerializeField] GameObject ManaStone;

    //public event Action EnemyTurns;
    //public event Action MyTurns;

    public bool isReady;

    [SerializeField] BattleUI battleUI;

    public TurnButton turnButton;

    public UIBasic startPoint;

    [SerializeField] TextMeshProUGUI startDescription;


    //public bool myTurn;

    public ETurn turn = ETurn.ChooseTurn;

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
        turn = ETurn.ChooseTurn;
    }



    public void WaitForTheBattle()
    {
        turn = ETurn.ReadyTurn;
    }


    public void BattleEndTurn()
    {
        turn = ETurn.ChooseTurn;
        PlayerManager.Instance.heroSkill.SetUse(true);
        IngameUIManager.Instance.ReadyTwo();
        TutorialManager.Instance.ExecuteFlag("TutorialBattle");
    }

    public void BattleReady()
    {
        turn = ETurn.ReadyTurn;
        turnButton.Setup();
        IngameUIManager.Instance.ReadyZero();


        battleUI.Open(-900, 0, Vector2.zero, turn, 0.2f);

        TutorialManager.Instance.ExecuteFlag("TutorialSetPlayer");
        TutorialManager.Instance.ExecuteFlag("HeroSkillLock");
        TutorialManager.Instance.ExecuteFlag("NegoLock");
        TutorialManager.Instance.ExecuteFlag("AlliesTip", true);
        TutorialManager.Instance.ExecuteFlag("StartButtonLock", true);
    }

    public int turnNumber = 0;

    public void BattleStart()
    {

        if (PlayerManager.Instance.IsPlayerIn())
        {
            turnNumber = 0;
            IngameUIManager.Instance.ReadyTwo();
            
            if (PlayerManager.Instance.AlliesStructure.Count > 0)
            {
                IngameUIManager.Instance.Guide();
                
            }

            TutorialManager.Instance.ExecuteFlag("EnemyAttackTip", true);
            TutorialManager.Instance.ExecuteFlag("TurnButtonLock", true);
            TutorialManager.Instance.ExecuteFlag("EnemyFive");
            TutorialManager.Instance.ExecuteFlag("AlliesWindow");
            TutorialManager.Instance.ExecuteFlag("KillEnemy");
            TutorialManager.Instance.ExecuteFlag("EliteOpen");


            BatchManager.Instance.BattleStart();
            //IngameUIManager.Instance.BattleIn();
            //IngameUIManager.Instance.RelicsClose();
            AudioManager.Instance.Play("MyTurn");
            turn = ETurn.Myturn;
            turnButton.SetTurn(turn);


            battleUI.Open(-900, 0, Vector2.zero, turn);

            EnemyManager.Instance.SetIcon();
            PlayerManager.Instance.SetIcon();

            PlayerManager.Instance.pStructure.ManaZero();

            PlayerManager.Instance.PlayerBTS();
            PlayerManager.Instance.AlliesBTS();

            PlayerManager.Instance.heroSkill.SetUse(false);
            PlayerManager.Instance.SetAlliesInstructed();

            GlobalEventManager.Instance.OnBattleStart();
            GlobalEventManager.Instance.OnMyTurnStart();
            PlayerManager.Instance.row.RowTurnStart();

            PlayerManager.Instance.row.SetSequence();
            EnemyManager.Instance.row.SetSequence();

            PlayerManager.Instance.row.EmphasizeSequence();
            EnemyManager.Instance.row.EmphasizeSequence();


            if (PlayerPrefs.GetInt("AutoMoving", 1) == 1)
            {
                PlayerManager.Instance.row.SetNextCell();
            }
            else
            {
                PlayerManager.Instance.row.Capture();
            }

                EnemyManager.Instance.row.SetNextCell();

            if (turn == ETurn.Myturn)
            {
                CardManager.Instance.Draw();
            }
        }
    }

    public void AmbushStart()
    {
        battleUI.Open(-900, 0, Vector2.zero, turn);
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => battleUI.Open(-900, 0, Vector2.zero, turn), 1f);
        CardManager.Instance.AbandonAll();
        GlobalEventManager.Instance.OnEnemyTurnStart();
        turn = ETurn.EnemyTurn;
        button.color = Color.yellow;
        text.text = "Enemy Turn";
        EnemyManager.Instance.SetIcon();
        EnemyManager.Instance.Behavior();

    }

    public void MyTurnStart()
    {
        if (turn == ETurn.EnemyTurn)
        {
            turnNumber++;

            //TutorialManager.Instance.ExecuteFlag("HeroSkillLock");
            TutorialManager.Instance.ExecuteFlag("TutorialFront", true);


            PlayerManager.Instance.SetNext();
            EnemyManager.Instance.SetNext();
            turn = ETurn.Myturn;
            turnButton.SetTurn(turn);
            //ActionQueueManager.Instance.EnqueueEmpty(0.5f);
            ActionQueueManager.Instance.EnqueueVoidAction(() => battleUI.Open(-900, 0, Vector2.zero, turn));
            ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play("MyTurn"));
            ActionQueueManager.Instance.EnqueueEmpty(0.3f);

            if (PlayerManager.Instance.AlliesStructure.Count > 0)
            {
                IngameUIManager.Instance.Guide();
            }

            PlayerManager.Instance.heroSkill.SetUse(false);
            PlayerManager.Instance.SetAlliesInstructed();

            PlayerManager.Instance.PlayerBTS();
            PlayerManager.Instance.AlliesBTS();
            GlobalEventManager.Instance.OnMyTurnStart();
            PlayerManager.Instance.row.RowTurnStart();

            PlayerManager.Instance.row.SetSequence();
            EnemyManager.Instance.row.SetSequence();

            PlayerManager.Instance.row.EmphasizeSequence();
            EnemyManager.Instance.row.EmphasizeSequence();

            if (PlayerPrefs.GetInt("AutoMoving", 1) == 1)
            {
                PlayerManager.Instance.row.SetNextCell();
            }
            else
            {
                PlayerManager.Instance.row.Capture();
            }


                EnemyManager.Instance.row.SetNextCell();

            if (turn == ETurn.Myturn)
            {
                CardManager.Instance.Draw();
            }
            //MyTurns?.Invoke();

            //turn = ETurn.Myturn;

        }
    }


    public void OnClickTurn()
    {
        if (turn == ETurn.Myturn)
        {

            MyTurnEnd();
            
        }

        if (turn == ETurn.ReadyTurn)
        {
            BattleStart();
        }
    }

    public void MyTurnEnd()
    {
        GlobalEventManager.Instance.OnMyTurnEnd();
        
        CardManager.Instance.AbandonAll();
        PlayerManager.Instance.PTurnEndBuff();
        AudioManager.Instance.Play("TurnEnd");
        PlayerManager.Instance.pStructure.ManaZero();

        AlliesTurnStart();
    }


    public void AlliesTurnStart()
    {
        if (PlayerManager.Instance.IsAlliesExist())
        {
            if (turn == ETurn.Myturn)
            {
                turn = ETurn.AlliesTurn;
                turnButton.SetTurn(turn);

                //ActionQueueManager.Instance.EnqueueEmpty(0.5f);
                ActionQueueManager.Instance.EnqueueVoidAction(() => battleUI.Open(-900, 0, Vector2.zero, ETurn.AlliesTurn));
                ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play("MyTurn"));
                ActionQueueManager.Instance.EnqueueEmpty(0.5f);

                ActionQueueManager.Instance.EnqueueVoidAction(() => AlliesTurn());

            }
        }
        else
        {
            PlayerManager.Instance.row.RowTurnEnd();
            EnemyTurnStart();
        }
        
    }

    public void AlliesTurn()
    {
        GlobalEventManager.Instance.OnAlliesTurnStart();
        PlayerManager.Instance.AlliesBehavior();

    }

    
    public void AlliesTurnEnd()
    {
        GlobalEventManager.Instance.OnAlliesTurnEnd();
        PlayerManager.Instance.row.RowTurnEnd();
        PlayerManager.Instance.ATurnEndBuff();
        ActionQueueManager.Instance.EnqueueVoidAction(EnemyTurnStart);

    }




    public void EnemyTurnStart()
    {
        if (turn == ETurn.Myturn || turn == ETurn.AlliesTurn)
        {

            turn = ETurn.EnemyTurn;
            turnButton.SetTurn(turn);


            TutorialManager.Instance.ExecuteFlag("TurnEndTip");


            //ActionQueueManager.Instance.EnqueueEmpty(0.5f);
            ActionQueueManager.Instance.EnqueueVoidAction(() => battleUI.Open(-900, 0, Vector2.zero, turn));
            ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play("EnemyTurn"));
            ActionQueueManager.Instance.EnqueueEmpty(0.4f);


            ActionQueueManager.Instance.EnqueueVoidAction(() => EnemyTurn());
        }
    }

    public void EnemyTurn()
    {

        EnemyManager.Instance.EnemyBTS();
        GlobalEventManager.Instance.OnEnemyTurnStart();
        EnemyManager.Instance.row.RowTurnStart();
        EnemyManager.Instance.Behavior();
    }


    public void EnemyTurnEnd()
    {
        GlobalEventManager.Instance.OnEnemyTurnEnd();
        EnemyManager.Instance.row.RowTurnEnd();
        EnemyManager.Instance.TurnEndBuff();
        ActionQueueManager.Instance.EnqueueVoidAction(MyTurnStart);
    }



}
