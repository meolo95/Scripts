using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
using DG.Tweening;
using System;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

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

        Setup();
    }

    public void Setup()
    {
        RegisterFlagActions();
    }


    public UIBasic allBack;
    public UIBasic Closer;







    int windowCount = 0;
    public void WindowOpen()
    {
        if (!StageManager.Instance.IsTutorial())
        {
            return;
        }
        switch (_tutorialBattleNumber)
        {
            case 0:
                if (windowCount != 0)
                {
                    return;
                }
                windowCount++;
                Closer.Open(0f, 0f, 0f);
                allBack.Open(0f, 0f, 0.5f);
                Windows[2].Open(0f, -150f, 0.5f);
                break;
            case 2:
                if (windowCount != 1)
                {
                    return;
                }
                windowCount++;
                Closer.Open(0f, 0f, 0f);
                allBack.Open(0f, 0f, 0.5f);
                Windows[3].Open(0f, -150f, 0.5f);
                break;
        }
    }

    public void SetWindowClose(int sequence)
    {
        Closer.Close(0f, 0f, 0f);
        allBack.Close(0f, 0f, 0.5f);
        Windows[sequence].Close(0f, -150f, 0.5f);
    }

    public void SetWindowCloseNext(int sequence)
    {
        Windows[sequence].Close(0f, -150f, 0.5f);
        Windows[sequence + 1].Open(0f, -150f, 0.5f);
    }



    private HashSet<string> activeFlags = new HashSet<string>();
    //private Dictionary<string, System.Action> flagActions = new Dictionary<string, System.Action>();
    private Dictionary<string, Delegate> flagActions = new Dictionary<string, Delegate>();

    private void RegisterFlagActions()
    {
        //flagActions["TutorialSetPlayer"] = () => SetPlayerPos(true);
        //flagActions["HeroSkillLock"] = () => SetHeroSkillLocked(true);
        //flagActions["TurnButtonLock"] = () => SetTurnButtonLock(true);
        //flagActions["TutorialFront"] = () => ActionQueueManager.Instance.EnqueueVoidAction(() => SetFrontCellsUp(true));
        //flagActions["EnemyAttackTip"] = () => ActionQueueManager.Instance.EnqueueVoidAction(() => EnemyAttackTips());
        //flagActions["TurnEndTip"] = () => TurnEndTip(true);
        //flagActions["HeroSkillTipOff"] = () => HeroSkillTipOff();
        //flagActions["TutorialBattle"] = () => TutorialBattleOver();
        //flagActions["NegoLock"] = () => SetNegoLock();
        //flagActions["NegoTipOn"] = () => NegoTipOn(true);
        //flagActions["TutorialFront"] = () => SetFrontCellsUp(true);
        // 필요한 만큼 계속 추가

        flagActions["TutorialSetPlayer"] = new Action(SetPlayerPos);
        flagActions["HeroSkillLock"] = new Action(SetHeroSkillLocked);
        flagActions["TurnButtonLock"] = new Action<bool>(SetTurnButtonLock);
        flagActions["TutorialFront"] = new Action<bool>((b) => ActionQueueManager.Instance.EnqueueVoidAction(() => SetFrontCellsUp(b)));
        flagActions["EnemyAttackTip"] = new Action<bool>((b) => ActionQueueManager.Instance.EnqueueVoidAction(() => EnemyAttackTips(b)));
        flagActions["TurnEndTip"] = new Action(TurnEndTip);
        flagActions["HeroSkillTipOff"] = new Action(HeroSkillTipOff);
        flagActions["TutorialBattle"] = new Action(TutorialBattleOver);
        flagActions["NegoLock"] = new Action(SetNegoLock);
        flagActions["NegoTipOn"] = new Action<Structure>(NegoTipOn);
        flagActions["EnemyFive"] = new Action(SetEnemyFive);
        flagActions["AlliesTip"] = new Action<bool>(AlliesTipOn);
        flagActions["StartButtonLock"] = new Action<bool>(SetTurnButtonLock);
        flagActions["AlliesWindow"] = new Action(AlliesWindow);
        flagActions["AlliesTipOn"] = new Action<Structure>(AlliesTipOn);
        flagActions["KillEnemy"] = new Action(KillEnemy);
        flagActions["EliteOpen"] = new Action(EliteOpen);
        flagActions["NegoTipOff"] = new Action(NegoTipOff);
    }

    public void ExecuteFlag(string flag)
    {
        if (!activeFlags.Contains(flag)) return;

        if (flagActions.TryGetValue(flag, out var del) && del is Action action)
        {
            action.Invoke();
        }
        else
        {
            Debug.LogWarning($"[TutorialManager] '{flag}' is not a parameterless Action or not registered.");
        }
    }

    public void ExecuteFlag<T>(string flag, T param)
    {
        if (!activeFlags.Contains(flag)) return;

        if (flagActions.TryGetValue(flag, out var del) && del is Action<T> typedAction)
        {
            typedAction.Invoke(param);
        }
        else
        {
            Debug.LogWarning($"[TutorialManager] '{flag}' is not an Action<{typeof(T).Name}> or not registered.");
        }
    }



    public void SetFlag(string key)
    {
        activeFlags.Add(key);
    }

    public bool HasFlag(string key)
    {
        return activeFlags.Contains(key);
    }




    public List<LineCell> CellDecoOrder(Pair<int, int>[] pairs, Row row)
    {
        return row.SetDecos(pairs);
    }

    public ActiveTargets Front;
    public ActiveTargets Back;

    public KeyListSO tutorialKeys;

    int _tutorialBattleNumber = 0;
    public int tutorialBattleNumber
    {
        get { return _tutorialBattleNumber; }
        set { _tutorialBattleNumber = value; }
    }

    public void TutorialBattleOver()
    {
        activeFlags.Clear();

        if (tutorialBattleNumber == 0)
        {
            SetTurnButtonLock(false);
            EnemyAttackTips(false);
        }

        if( tutorialBattleNumber == 1)
        {
            SetTurnButtonLock(false);
            SetCardBlock(false);
            NegoTipOff();
        }
        tutorialBattleNumber++;
    }

    public int[] tutorialPoolKeys;

    public int[] GetKeyPool()
    {
        int[] temp = new int[1];
        temp[0] = tutorialPoolKeys[_tutorialBattleNumber - 1];
        return temp;
    }

    public void EnqueueMethod(Action method)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(method);
    }


    public UIBasic[] Arrows;
    public UIBasic[] Tips;
    public UIBasic[] Windows;
    public UIBasic[] hands;


    public void SetPlayerPos()
    {
        LineCell temp = PlayerManager.Instance.row.SetDecoReady(1, 2);

        if(!PlayerManager.Instance.IsPlayerIn())
        {
            temp.SetOnMark(true);
            temp.SetSelect(true);

            //Utils.SetWorldPosition(Arrows[0], temp.transform.position + Vector3.up);
            Arrows[0].Open(0f, 0f, 0f);

            hands[0].Open(0f, 0f, 0f);
        }
        else
        {
            temp.SetDecoFree();
            temp.SetSelect(false);
            Arrows[0].Close(0f, 0f, 0f);

            hands[0].Close(0f, 0f, 0f);
        }
    }

    public void SetCardBlock(bool check)
    {
        CardManager.Instance.SetCardBlock(check);
    }

    public void EnemyAttackTips(bool check)
    {
        if (check)
        {
            Arrows[1].Open(0f, 0f, 0f);
            Tips[0].Open(0f, 0f, 0f);
        }
        else
        {
            Arrows[1].Close(0f, 0f, 0f);
            Tips[0].Close(0f, 0f, 0f);
        }
    }

    public void EliteOpen()
    {
        if (TurnManager.Instance.turnNumber == 0)
        {
            Windows[6].Open(-150f, 0f, 0.5f);
        }
    }
    
    public void TurnEndTip()
    {
        if (TurnManager.Instance.turn == ETurn.EnemyTurn)
        {
            Arrows[2].Close(0f, 0f, 0f);
            Tips[1].Close(0f, 0f, 0f);
            return;
        }

        if (TurnManager.Instance.turnNumber == 0)
        {
            if (CardManager.Instance.Hand.Count == 0)
            {
                Arrows[1].Close(0f, 0f, 0f);
                Tips[0].Close(0f, 0f, 0f);


                Arrows[2].Open(0f, 0f, 0f);
                Tips[1].Open(0f, 0f, 0f);
                SetTurnButtonLock(false);
            }
        }
    }

    public void KillEnemy()
    {
        Tips[6].OpenThenClose(0f, 0f, 0.5f, 2f);
    }



    public void HeroSkillTipOff()
    {
        //Arrows[3].Close(0f, 0f, 0f);
        Tips[2].Close(0f, 0f, 0f);
        Arrows[4].Close(0f, 0f, 0f);
        Arrows[5].Close(0f, 0f, 0f);
        hands[1].Close(0f, 0f, 0f);

        List<LineCell> allyTemp = CellDecoOrder(movable.xy, PlayerManager.Instance.row);
        foreach (var cell in allyTemp)
        {
            cell.SetDecoFree();
            cell.SetSelect(false);
            
        }

        foreach (var target in moveBlock.xy)
        {
            PlayerManager.Instance.row.SetUnMovable(target.Key, target.Value, false);
        }
        SetCardBlock(true);

        EnemyAttackTips(true);

    }

    public ActiveTargets moveBlock;
    public ActiveTargets movable;

    public void SetNegoLock()
    {
        Negotiation.Instance.locker.SetLock(true);
    }

    public void NegoTipOn(Structure target)
    {
        if (target != null)
        {
            if (target.state == State.Live)
            {
                if (target.Hp <= 8)
                {
                    Negotiation.Instance.locker.SetLock(false);
                    Arrows[1].Open(0f, 0f, 0f);
                    //Arrows[6].Open(0f, 0f, 0f);
                    hands[2].Open(0f, 0f, 0f);
                    Tips[4].Open(0f, 0f, 0f);

                    SetTurnButtonLock(true);
                    SetCardBlock(false);
                }
            }
        }

    }

    public void NegoTipOff()
    {
        Arrows[1].Close(0f, 0f, 0f);
        //Arrows[6].Close(0f, 0f, 0f);
        hands[2].Close(0f, 0f, 0f);
        Tips[4].Close(0f, 0f, 0f);
    }

    public void AlliesTipOn(bool check)
    {
        if (check)
        {
            Tips[5].Open(0f, 0f, 0.5f);
            //Arrows[10].Open(0f, 0f, 0.5f);
            hands[3].Open(0f, 0f, 0f);
        }
        else
        {
            Tips[5].Close(0f, 0f, 0.5f);
            hands[3].Close(0f, 0f, 0f);
            //Arrows[10].Close(0f, 0f, 0.5f);
        }
    }

    public void AlliesTipOn(Structure structure)
    {
        if (structure is FriendlyStructure ally)
        {
            Tips[5].Open(0f, 0f, 0.5f);
            //Arrows[10].Open(0f, 0f, 0.5f);
            hands[3].Open(0f, 0f, 0f);
            SetTurnButtonLock(true);
        }
    }


    public void AlliesWindow()
    {
        Closer.Open(0f, 0f, 0f);
        Windows[5].Open(-150f, 0f, 0.5f);
    }


    public void SetEnemyFive()
    {
        Arrows[1].OpenThenClose(0f, 0f, 0.5f, 2f);
        Tips[3].OpenThenClose(0f, 0f, 0.5f, 2f);
    }


    public void SetHeroSkillLocked()
    {
        if (TurnManager.Instance.turnNumber != 0)
        {
            PlayerManager.Instance.heroSkill.locker.SetLock(false);
            //Arrows[3].Open(0f, 0f, 0f);
            Tips[2].Open(0f, 0f, 0f);
            Arrows[4].Open(0f, 0f, 0f);
            Arrows[5].Open(0f, 0f, 0f);

            hands[1].Open(0f, 0f, 0f);


            List<LineCell> allyTemp = CellDecoOrder(movable.xy, PlayerManager.Instance.row);
            foreach (var cell in allyTemp)
            {
                cell.SetOnMark(true);
                cell.SetSelect(true);
            }

            foreach (var target in moveBlock.xy)
            {
                PlayerManager.Instance.row.SetUnMovable(target.Key, target.Value, true);
            }

            SetCardBlock(false);
            SetTurnButtonLock(true);
        }
        else
        {
            PlayerManager.Instance.heroSkill.locker.SetLock(true);


            //Utils.SetWorldPosition(Arrows[0], this.transform.position + Vector3.up);
        }
    }
    public void SetTurnButtonLock(bool check)
    {
        TurnManager.Instance.turnButton.locker.SetLock(check);
    }




    public void SetFrontCellsUp(bool check)
    {
        Sequence sequence = DOTween.Sequence();

        float intervalDelay = 0.05f;

        List<LineCell> allyTemp = CellDecoOrder(Front.xy, PlayerManager.Instance.row);
        List<LineCell> enemyTemp = CellDecoOrder(Front.xy, EnemyManager.Instance.row);

        if (check)
        {
            foreach (var cell in allyTemp)
            {
                cell.SetOnMark(true);
                cell.SetSelect(true);
                //sequence.AppendInterval(intervalDelay);

            }

            foreach (var cell in enemyTemp)
            {
                cell.SetOnMark(true);
                cell.SetSelect(true);
            }

            Windows[0].Open(300f, 0f, 0.5f);
        }
        else
        {
            foreach (var cell in allyTemp)
            {
                cell.SetDecoFree();
                cell.SetSelect(false);
            }

            foreach (var cell in enemyTemp)
            {
                cell.SetDecoFree();
                cell.SetSelect(false);
            }
            Windows[0].Close(300f, 0f, 0.5f);
        }
    }

    public void SetBackCellsUp(bool check)
    {

        Sequence sequence = DOTween.Sequence();

        float intervalDelay = 0.05f;

        List<LineCell> allyTemp = CellDecoOrder(Back.xy, PlayerManager.Instance.row);
        List<LineCell> enemyTemp = CellDecoOrder(Back.xy, EnemyManager.Instance.row);

        if (check)
        {
            SetFrontCellsUp(false);
            foreach (var cell in allyTemp)
            {
                cell.SetOnMark(true);
                cell.SetSelect(true);

            }

            foreach (var cell in enemyTemp)
            {
                cell.SetOnMark(true);
                cell.SetSelect(true);
            }

            Windows[1].Open(0f, 300f, 0.5f);
        }
        else
        {
            foreach (var cell in allyTemp)
            {
                cell.SetDecoFree();
                cell.SetSelect(false);
            }

            foreach (var cell in enemyTemp)
            {
                cell.SetDecoFree();
                cell.SetSelect(false);
            }
            Windows[1].Close(0f, 300f, 0.5f);

            SetHeroSkillLocked();
        }
    }

}
