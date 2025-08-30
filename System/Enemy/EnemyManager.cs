using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;


public class EnemyManager : StructureManager
{
    public static EnemyManager Instance;

    [SerializeField] GameObject enemyObject;

    //public EnemyStructure[] eStructures; // 빈 적 기물
    public EnemyStructure[][] eStructures = new EnemyStructure[4][];

    public List<Structure> enemyStructures = new List<Structure>(); //필드 위의 적 기물

    public Sprite[] sprites;


    //public event Action Die;
    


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

    
    public void SetUp()
    {
        Create();
        MiddleStructure = new GameObject();
        middle = MiddleStructure.AddComponent<Structure>();
        MiddleStructure.transform.position = new Vector3(4.5f, 0f, 0f);
    }


    public void Create() 
    {
        for (int i = 0; i < 4; i++)
        {
            if (i == 0 || i == 2)
            {
                eStructures[i] = new EnemyStructure[3];
                for (int j = 0; j < 3; j++)
                {
                    GameObject e = Instantiate(enemyObject, new Vector3(i * 2, 0f, 0f), Quaternion.identity);
                    eStructures[i][j] = e.GetComponent<EnemyStructure>();
                    eStructures[i][j].awakeSet();
                }
            }
            else
            {
                eStructures[i] = new EnemyStructure[4];
                for (int j = 0; j < 4; j++)
                {
                    GameObject e = Instantiate(enemyObject, new Vector3(i * 2, 0f, 0f), Quaternion.identity);
                    eStructures[i][j] = e.GetComponent<EnemyStructure>();
                    eStructures[i][j].awakeSet();
                }
            }
            
        }
        
    }


    public void BattleReady(EnemyRow[] enemyGroup, bool IsElite = false)
    {
        row.ResetStructure();

        int rows = enemyGroup.GetLength(0);

        for (int i = rows - 1; i >= 0; i--)
        {
            int cols = enemyGroup[i].enemies.Length;
            for (int j = cols - 1; j >= 0; j--)
            {
                var enemy = enemyGroup[i].enemies[j];
                if (enemy == null)
                {
                    continue;
                }
                Debug.Log("IsEliteNode : " + IsElite);
                var temp = enemyGroup[i].enemies[j].GetEnemy(IsElite);
                Debug.Log("First : " + temp.IsElite);

                eStructures[i][j].SetUp(temp);
                eStructures[i][j].gameObject.SetActive(true);

                enemyStructures.Add(eStructures[i][j]);
                eStructures[i][j].FieldIn();

                row.PlaceStructure(eStructures[i][j], i, j);
            }
        }

    }

    public void EnemyBTS()
    {
        foreach (var structure in enemyStructures)
        {
            structure.BeforeTurnStart();
        }
    }


    public void SetIcon()
    {
        if (enemyStructures.Count != 0)
        {

            foreach (EnemyStructure eStructure in enemyStructures)
            {
                if (eStructure.BuffManager.BuffNumber(Buff.Sleep) == 0)
                {
                    eStructure.Behavior.SettingState();
                }
                eStructure.Behavior.WhoTarget();
            }
        }
    }

    public void TurnEndBuff()
    {
        for (int i = enemyStructures.Count - 1; i >= 0; i--)
        {
            enemyStructures[i].BuffMinus();
        }
    }


    IEnumerator Wait()
    {
        ActionQueueManager.Instance.EnqueueVoidAction(DoNoting, 0.7f);

        List<EnemyStructure> eStructures = new List<EnemyStructure>();
        //eStructures.Reverse();
        foreach (var cell in row.AllCells)
        {
            if (cell.IsActive())
            {
                EnemyStructure eStructure = cell.GetStructure() as EnemyStructure;
                eStructures.Add(eStructure);
            }
        }
        eStructures.Reverse();
        foreach (var eStructure in eStructures)
        {
            eStructure.StructureOutLine(true);
            if (eStructure.state == State.Live)
            {
                if (eStructure.BuffManager.BuffNumber(Buff.Sleep) == 0)
                {
                    eStructure.PlaySound();
                    ActionQueueManager.Instance.EnqueueVoidAction(DoNoting, 0.2f);
                    eStructure.Behavior.Behavior();
                    if (eStructure.state == State.Live)
                    {
                        ActionQueueManager.Instance.EnqueueVoidAction(() => eStructure.Behavior.IsAfterBehavior = false);
                        ActionQueueManager.Instance.EnqueueVoidAction(() => eStructure.cell.LookReset());
                    }
                }
                else
                {
                    ActionQueueManager.Instance.EnqueueVoidAction(DoNoting, 0.2f);
                    ActionQueueManager.Instance.EnqueueVoidAction(() => eStructure.Behavior.IsAfterBehavior = false);
                    ActionQueueManager.Instance.EnqueueVoidAction(() => eStructure.cell.LookReset());
                }

            }
            eStructure.StructureOutLine(false);
            EnemyManager.Instance.IfBattleEnd();
            if (TurnManager.Instance.turn == ETurn.ReadyTurn)
            {
                break;
            }
        }

        if (TurnManager.Instance.turn == ETurn.EnemyTurn)
        {
            ActionQueueManager.Instance.EnqueueVoidAction(TurnManager.Instance.EnemyTurnEnd);
        }

        yield return null;


    }
    public void SetNext()
    {
        List<EnemyStructure> eStructures = new List<EnemyStructure>();
        //eStructures.Reverse();
        foreach (var cell in row.AllCells)
        {
            if (cell.IsActive())
            {
                EnemyStructure eStructure = cell.GetStructure() as EnemyStructure;
                eStructures.Add(eStructure);
            }
        }
        eStructures.Reverse();

        foreach (var eStructure in eStructures)
        {
            if (eStructure.state == State.Live)
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() =>
                {
                    if (eStructure.state == State.Live)
                    {
                        if (eStructure.Behavior != null)
                        {
                            eStructure.Behavior.PredictBack();
                        }
                    }
                });
            }
        }
        ActionQueueManager.Instance.EnqueueVoidAction(SetNextBehavior);
        foreach (var eStructure in eStructures)
        {
            if (eStructure.state == State.Live)
            {
                var local = eStructure;
                ActionQueueManager.Instance.EnqueueVoidAction(() =>
                {
                    if (local.state == State.Live && local.Behavior != null)
                    {
                        local.Behavior.IsAfterBehavior = true;
                    }
                });
            }

            if (eStructure.state == State.Live)
            {
                var local = eStructure;
                ActionQueueManager.Instance.EnqueueVoidAction(() =>
                {
                    if (local.state == State.Live && local.cell != null)
                    {
                        local.cell.LookReset();
                    }
                });
            }
        }
    }



    public void Behavior()
    {
        StartCoroutine(Wait());
    }
    public void SetNextBehavior()
    {
        if (enemyStructures.Count != 0)
        {
            foreach (EnemyStructure eStructure in enemyStructures)
            {
                eStructure.Behavior.SetState();
                eStructure.Behavior.WhoTarget();
            }
        }
    }
    
    
    void DoNoting()
    {

    }

    public void EnemyDie(EnemyStructure structure)
    {
        ExcludeEnemy(structure);
    }


    public void IfBattleEnd()
    {
        if (enemyStructures.Count == 0)
        {
            CardManager.Instance.AbandonAll();
            TurnManager.Instance.turn = ETurn.WaitTurn;
            //ClearLine();

            //ActionQueueManager.Instance.EnqueueVoidAction(ClearLine, 1f);
            //ActionQueueManager.Instance.EnqueueVoidAction(BattleEndCheck, 2f);
            //ActionQueueManager.Instance.Queueing(false);

            ActionQueueManager.Instance.Regist();
        }
    }


    public void ExcludeEnemy(EnemyStructure structure)
    {
        enemyStructures.Remove(structure);
        GlobalEventManager.Instance.OnAnyoneDie(structure);
    }

    public void BattleEndCheck()
    {
        TurnManager.Instance.WaitForTheBattle();
        ClearLine();
        StageManager.Instance.EnemyStageEnd();
        //ActionQueueManager.Instance.Queueing(false);
        ActionQueueManager.Instance.IsRegisterd = false;
    }

}
