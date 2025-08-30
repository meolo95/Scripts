using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BehaviorCommand : MonoBehaviour
{
    public static BehaviorCommand Instance;

    //public EnemyBehavior behavior;

    public CommandLine command;

    public Row alliesRow;
    public Row enemyRow;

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

    public void Setup()
    {

        CellTaker.Instance.DownCell += SetTargetNull;
        CellTaker.Instance.UpCell += SetTarget;
        CellTaker.Instance.RDownCell += SetPositionNull;
        CellTaker.Instance.RUpCell += SetNextPosition;

        command.Setup();
    }

    public bool isDragable(LineCell cell)
    {
        if (TurnManager.Instance.turn == ETurn.Myturn)
        {
            if (cell.GetStructure() is FriendlyStructure enemyStructure)
            {
                if (enemyStructure.Behavior.CurrentActives.type == Type.Attack)
                {
                    if (enemyStructure.BuffManager.BuffNumber(Buff.Sleep) != 0)
                    {
                        return false;
                    }
                    return true;
                }
            }
        }
        return false;
    }
    public bool IsRDragable(LineCell cell)
    {
        if (TurnManager.Instance.turn == ETurn.Myturn)
        {
            if (cell.GetStructure() is FriendlyStructure enemyStructure)
            {
                if (enemyStructure.BuffManager.BuffNumber(Buff.Sleep) != 0)
                {
                    return false;
                }
                return true;
            }
        }
        return false;
    }


    public void SetTargetNull(LineCell cell)
    {
        if (isDragable(cell))
        {
            var enemy = cell.GetStructure() as EnemyStructure;
            enemy.PlaySound();
            cell.SelectCell(true);
            command.isDrag = true;
            command.EraseLine(cell);
            command.startCell = cell;
            AudioManager.Instance.Play("Handle", PlayType.Loop, true);
            AudioManager.Instance.Play("StructureSelect");
        }

    }

    public void SetTarget(LineCell cell)
    {
        if (command.isDrag)
        {
            if (command.target != null)
            {
                if (cell.GetStructure() is FriendlyStructure enemyStructure)
                {
                    enemyStructure.SetInstruct(true);
                    
                    if (command.onCell.TauntCheck(cell))
                    {
                        enemyStructure.Behavior.SetTarget(command.target);
                        AudioManager.Instance.Play("TargetSelect");
                    }
                    else
                    {
                        AudioManager.Instance.Play("TargetBlock");
                        command.target.UIs.StringSpawn(LocalizationManager.GetLocalizedText("TargetingGuide"), Color.yellow);
                        command.TargetPredictBack(command.onCell);
                    }


                }
            }
            else
            {
                if (cell.GetStructure() is FriendlyStructure enemyStructure)
                {
                    enemyStructure.SetInstruct(true);
                    enemyStructure.Behavior.SetTarget(null);
                    command.TargetPredictBack(command.onCell);
                }
            }

            cell.SelectCell(false);
            command.EraseLine(cell);
            command.isDrag = false;
            AudioManager.Instance.Stop("Handle", true);
        }
    }


    public void SetPositionNull(LineCell cell)
    {
        if (IsRDragable(cell))
        {
            var enemy = cell.GetStructure() as EnemyStructure;
            enemy.PlaySound();
            cell.SelectCell(true);
            command.isRDrag = true;
            command.startCell = cell;
            AudioManager.Instance.Play("Handle", PlayType.Loop, true);
            AudioManager.Instance.Play("StructureSelect");
        }
    }
    public void SetNextPosition(LineCell cell)
    {
        if (command.isRDrag)
        {
            if (command.onCell != null)
            {
                if (command.IsInRange(command.onCell))
                {
                    if (command.onCell.IsMovablePredict(cell))
                    {
                        if (cell.GetStructure() is FriendlyStructure enemy)
                        {
                            enemy.SetInstruct(true);
                            enemy.Behavior.SetNextCell(command.onCell);
                            AudioManager.Instance.Play("TargetSelect");
                        }
                    }
                    else
                    {
                        AudioManager.Instance.Play("TargetBlock");
                        cell.GetStructure().UIs.StringSpawn(LocalizationManager.GetLocalizedText("MovingGuide"), Color.yellow);
                    }
                }
                else
                {
                    AudioManager.Instance.Play("TargetBlock");
                    cell.GetStructure().UIs.StringSpawn(LocalizationManager.GetLocalizedText("RangeMovingGuide"), Color.yellow);
                }
                
            }

            cell.SelectCell(false);
            command.isRDrag = false;
            command.RangeCellOut(command.startCell.GetStructure());
            command.EraseLine(cell.linedrawG);
            AudioManager.Instance.Stop("Handle", true);
        }
    }

    public void DrawDottedLine()
    {
        foreach (var cell in alliesRow.AllCells)
        {
            command.DrawDotted(cell);
        }

        foreach (var cell in enemyRow.AllCells)
        {
            command.DrawDotted(cell);
        }
    }

    public GameObject overSeeScreen;
    public GameObject overSeeGround;
    public bool isOverSee;
    public ButtonDeco eyeDeco;
    public void OverSee()
    {
        if (TurnManager.Instance.turn != ETurn.Myturn)
        {
            return;
        }

        isOverSee = !isOverSee;
        command.isDrag = false;
        command.isRDrag = false;

        overSeeScreen.SetActive(isOverSee);
        overSeeGround.SetActive(isOverSee);

        if (!isOverSee)
        {
            if (TurnManager.Instance.turn == ETurn.Myturn)
            {
                AudioManager.Instance.Play("OverSeeOff");
                eyeDeco.SetSelected(false);

                foreach (var cell in alliesRow.AllCells)
                {
                    //command.DrawLine(cell);

                    if(cell.IsActive())
                    {
                        command.EraseLine(cell);
                        command.TargetPredictBackOverSee(cell);
                    }

                }

                foreach (var cell in enemyRow.AllCells)
                {
                    //command.DrawLine(cell);

                    if (cell.IsActive())
                    {
                        command.EraseLine(cell);
                        command.TargetPredictBackOverSee(cell);
                    }


                }
            }
        }
        else
        {
            if (TurnManager.Instance.turn == ETurn.Myturn)
            {
                AudioManager.Instance.Play("OverSeeOn");
                eyeDeco.SetSelected(true);

                foreach (var cell in alliesRow.AllCells)
                {
                    command.DrawLine(cell);

                    command.TargetPredictOverSee(cell);
                }

                foreach (var cell in enemyRow.AllCells)
                {
                    command.DrawLine(cell);
                    command.TargetPredictOverSee(cell);
                }

            }
        }
    }

    private void Update()
    {
        command.Drag();






        foreach (var cell in alliesRow.AllCells)
        {
            if (cell.GetStructure() is EnemyStructure enemy)
            {
                if (isDragable(cell))
                {
                    enemy.possibleOutline.SetActive(true);
                    continue;
                }
                enemy.possibleOutline.SetActive(false);
            }

        }

        foreach (var cell in enemyRow.AllCells)
        {
            if (cell.GetStructure() is EnemyStructure enemy)
            {
                if (isDragable(cell))
                {
                    enemy.possibleOutline.SetActive(true);
                    continue;
                }
                enemy.possibleOutline.SetActive(false);
            }
        }


        if (TurnManager.Instance.turn == ETurn.Myturn)
        {
            foreach (var cell in alliesRow.AllCells)
            {
                command.DrawDotted(cell);
                command.DrawDottedG(cell);
            }

            foreach (var cell in enemyRow.AllCells)
            {
                command.DrawDotted(cell);
                command.DrawDottedG(cell);
            }
        }
        else
        {
            foreach (var cell in alliesRow.AllCells)
            {
                command.EraseDotted(cell);
                command.EraseLine(cell.dottedLineG);
            }

            foreach (var cell in enemyRow.AllCells)
            {
                command.EraseDotted(cell);
                command.EraseLine(cell.dottedLineG);
            }
        }
    }

    
}
