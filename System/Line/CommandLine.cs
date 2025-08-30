using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;
using static UnityEngine.RuleTile.TilingRuleOutput;

[System.Serializable]
public class CommandLine
{
    public IfInRange range => AddressableManager.Instance.GetCached<IfInRange>("IfInRangeMovable");

    public void Setup()
    {
        CellTaker.Instance.OverCell += SetOver;
        CellTaker.Instance.ExitCell += SetOut;
    }

    public void SetOver(LineCell cell)
    {
        target = cell.GetStructure();
        onCell = cell;
        DrawLine(onCell);
        TargetPredict();

        cell.dottedLineG.SetLayer("Line");

        if (isDrag)
        {
            TargetPredict(startCell);
        }

    }

    public void SetOut(LineCell cell)
    {
        if (isDrag)
        {
            TargetPredictBack(onCell);
        }
        else
        {
            EraseLine();
            SetLineDraw(false);
        }

        cell.dottedLineG.SetLayer("Cell");

        target = null;
        onCell = null;
    }

    

    //public LineDraw linedraw;

    public LineCell startCell;

    public Structure target;
    public LineCell onCell;

    public bool isDrag;
    public bool isRDrag;



    public void Drag()
    {
        if (isDrag)
        {
            LineDraw linedot = startCell.dottedLine;
            linedot.SetActive(false);


            LineDraw linedraw = startCell.linedraw;
            Vector3 mousePos = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 1f);

            
            linedraw.SetActive(true);
            linedraw.DrawCurve(startCell.transform.position, mousePos, 51, 0.3f);
            if (target != null && onCell.IsActive())
            {
                if (onCell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                {
                    linedraw.SetColor(true);
                }
                else
                {
                    linedraw.SetColor(false);
                }
            }
            else
            {
                linedraw.SetColor(false);
            }
        }

        if (isRDrag)
        {
            RangeCellChoice(range, startCell.GetStructure());

            LineDraw linedraw = startCell.linedrawG;
            Vector3 mousePos = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 1f);


            linedraw.SetActive(true);
            linedraw.DrawCurve(startCell.transform.position, mousePos, 51);

            if (IsInRange(onCell))
            {
                linedraw.SetGreen();
            }
            else
            {
                linedraw.SetColor(false);
            }
        }

    }

    public void TargetPredict(LineCell cell)
    {
        if (cell.GetStructure() is EnemyStructure enemyStructure)
        {
            //List<LineCell> DestCells = enemyStructure.Behavior.targetCells();
            enemyStructure.Behavior.RangeCellChoice();

            CellChoice(onCell, enemyStructure);

            enemyStructure.Behavior.Predict(onCell);
        }
    }

    
    public void TargetPredictOverSee(LineCell cell)
    {
        if (isDrag)
        {
            return;
        }

        if (cell.GetStructure() is EnemyStructure enemyStructure)
        {
            LineDraw linedraw = cell.linedraw;
            if (TurnManager.Instance.turn == ETurn.ReadyTurn)
            {
                return;
            }
            if (!enemyStructure.Behavior.IsAfterBehavior)
            {
                EraseLine();
                return;
            }

            List<LineCell> DestCells = enemyStructure.Behavior.targetCells();
            enemyStructure.Behavior.RangeCellChoice();
            foreach (LineCell cells in DestCells)
            {
                cells.Choosen(cell.GetStructure());
            }
            enemyStructure.Behavior.Predict();
        }
    }


    public void TargetPredict()
    {
        if (isDrag)
        {
            return;
        }

        if (onCell.GetStructure() is EnemyStructure enemyStructure)
        {
            LineDraw linedraw = onCell.linedraw;
            if (TurnManager.Instance.turn == ETurn.ReadyTurn)
            {
                return;
            }
            if (!enemyStructure.Behavior.IsAfterBehavior)
            {
                EraseLine();
                return;
            }

            List<LineCell> DestCells = enemyStructure.Behavior.targetCells();
            enemyStructure.Behavior.RangeCellChoice();
            foreach (LineCell cells in DestCells)
            {
                cells.Choosen(onCell.GetStructure());
            }
            enemyStructure.Behavior.Predict();
        }

    }

    public void TargetPredictBack(LineCell onCell)
    {
       if (startCell.GetStructure() is EnemyStructure enemyStructure)
       {
            enemyStructure.Behavior.PredictBack(onCell);
       }
    }

    public void TargetPredictBackOverSee(LineCell onCell)
    {
        if (onCell.GetStructure() is EnemyStructure enemyStructure)
        {
            enemyStructure.Behavior.PredictBack(onCell);
        }
    }


    bool isLineDraw;

    public void SetLineDraw(bool check)
    {
        isLineDraw = check;
    }

    public void DrawLine(LineCell inCell)
    {
        if (isDrag)
        {
            return;
        }

        if (inCell.GetStructure() is EnemyStructure enemyStructure)
        {
            LineDraw linedraw = inCell.linedraw;
            if (TurnManager.Instance.turn == ETurn.ReadyTurn)
            {
                return;
            }
            if (!enemyStructure.Behavior.IsAfterBehavior)
            {
                linedraw.SetActive(false);
                return;
            }

            



            if (enemyStructure.Behavior.CurrentActives.type != Type.Attack)
            {
                linedraw.SetActive(false);
                return;
            }

            linedraw.SetActive(true);
            //targetM.SetTarget(targetCell.transform.position);

            LineCell destCell = enemyStructure.Behavior.targetCell();

            if (destCell == null)
            {
                linedraw.SetActive(false);
                return;
            }

            SetLineDraw(true);

            if (inCell.row == destCell.row)
            {
                linedraw.SetBlue();
                //targetM.SetColor(false);
            }
            else
            {
                linedraw.SetRed();
                //targetM.SetColor(true);
            }

            if (inCell.cellIndex.Item1 == destCell.cellIndex.Item1 && inCell.row == destCell.row)
            {
                linedraw.DrawLeftCurve(inCell.transform.position, destCell.transform.position);
                //linedraw.DrawCurve(transform.position, targetCell.transform.position);
            }
            else if (onCell == destCell)
            {

            }
            else
            {
                if (inCell.cellIndex.Item2 == 0 || destCell.cellIndex.Item2 == 0)
                {
                    linedraw.DrawCurve(inCell.transform.position, destCell.transform.position, 51, 0.5f);
                }
                else
                {
                    linedraw.DrawCurve(inCell.transform.position, destCell.transform.position, 51);
                }
            }
        }
        else
        {
            EraseLine(inCell);
        }
    }

    public void DrawDotted(LineCell inCell)
    {

        if (inCell.GetStructure() is EnemyStructure enemyStructure)
        {
            LineDraw linedraw = inCell.dottedLine;

            if (isDrag)
            {
                if (inCell == startCell)
                {
                    linedraw.SetActive(false);
                }

                return;
            }


            if (isLineDraw)
            {
                if (inCell == onCell)
                {
                    linedraw.SetActive(false);
                }

                return;
            }

            if (TurnManager.Instance.turn == ETurn.ReadyTurn)
            {
                return;
            }
            if (!enemyStructure.Behavior.IsAfterBehavior)
            {
                linedraw.SetActive(false);
                return;
            }


            if (enemyStructure.Behavior.state == EnemyState.Melee)
            {
                linedraw.SetActive(false);
                inCell.MeleeCell(true);
                return;
            }


            if (enemyStructure.Behavior.CurrentActives.type != Type.Attack)
            {
                linedraw.SetActive(false);
                return;
            }


            //targetM.SetTarget(targetCell.transform.position);

            LineCell destCell = enemyStructure.Behavior.targetCell();
            if (destCell == null)
            {
                linedraw.SetActive(false);
                return;
            }


            linedraw.SetActive(true);

            if (inCell.row == destCell.row)
            {
                linedraw.SetBlue();
                //targetM.SetColor(false);
            }
            else
            {
                linedraw.SetRed();
                //targetM.SetColor(true);
            }

            if (inCell.cellIndex.Item1 == destCell.cellIndex.Item1 && inCell.row == destCell.row)
            {
                linedraw.DrawLeftCurve(inCell.transform.position, destCell.transform.position);
                //linedraw.DrawCurve(transform.position, targetCell.transform.position);
            }
            else if (onCell == destCell)
            {

            }
            else
            {
                if (inCell.cellIndex.Item2 == 0 || destCell.cellIndex.Item2 == 0)
                {
                    linedraw.DrawCurve(inCell.transform.position, destCell.transform.position, 51, 0.5f);
                }
                else
                {
                    linedraw.DrawCurve(inCell.transform.position, destCell.transform.position, 51);
                }
            }

        }
        else
        {
            EraseDotted(inCell);
        }
    }

    public void DrawDottedG(LineCell inCell)
    {
        LineDraw linedraw = inCell.dottedLineG;
        if (inCell.GetStructure() is EnemyStructure enemyStructure)
        {

            if (TurnManager.Instance.turn == ETurn.ReadyTurn)
            {
                return;
            }
            if (!enemyStructure.Behavior.IsAfterBehavior)
            {
                linedraw.SetActive(false);
                return;
            }




            //targetM.SetTarget(targetCell.transform.position);

            LineCell destCell = enemyStructure.Behavior.nextCell;
            if (destCell == null)
            {
                linedraw.SetActive(false);
                return;
            }
            linedraw.SetActive(true);

            linedraw.SetGreen();

            if (inCell.cellIndex.Item1 == destCell.cellIndex.Item1 && inCell.row == destCell.row)
            {
                linedraw.DrawLeftCurve(inCell.truePos.position, destCell.truePos.position);
                //linedraw.DrawCurve(transform.position, targetCell.transform.position);
            }
            else if (onCell == destCell)
            {

            }
            else
            {
                if (inCell.cellIndex.Item2 == 0 || destCell.cellIndex.Item2 == 0)
                {
                    linedraw.DrawCurve(inCell.truePos.position, destCell.truePos.position, 51);
                }
                else
                {
                    linedraw.DrawCurve(inCell.truePos.position, destCell.truePos.position, 51);
                }
            }

        }
        else
        {
            EraseLine(linedraw);
        }
    }

    public void EraseLine()
    {
        //targetM.OffTarget();
        if (onCell == null)
        {
            return;
        }
        if (onCell.GetStructure() is EnemyStructure enemyStructure)
        {
            LineDraw linedraw = onCell.linedraw;
            linedraw.SetActive(false);
            enemyStructure.Behavior.PredictBack();
        }
    }

    public void EraseLine(LineCell cell)
    {
        LineDraw linedraw = cell.linedraw;
        linedraw.SetActive(false);
        
        if (cell.GetStructure() is EnemyStructure enemyStructure)
        {
            enemyStructure.Behavior.PredictBack();
        }
    }

    public void EraseDotted(LineCell cell)
    {
        LineDraw linedraw = cell.dottedLine;
        linedraw.SetActive(false);
        cell.MeleeCell(false);
    }
    public void EraseLine(LineDraw linedraw)
    {
        linedraw.SetActive(false);

    }

    public void CellChoice(LineCell target, EnemyStructure caster)
    {
        List<LineCell> temp = new List<LineCell>();
        if (caster.Behavior.CurrentActives.type == Type.Attack)
        {
            foreach (var active in caster.Behavior.CurrentActives.actives.Key)
            {
                foreach (var cell in active.Key.Targets(target, active.Key.activeTargets, caster))
                {
                    if (!temp.Contains(cell))
                    {
                        cell.Choosen(caster);
                        temp.Add(cell);
                    }
                }
            }

        }
        else if (caster.Behavior.CurrentActives.type == Type.Spell)
        {
            foreach (var active in caster.Behavior.CurrentActives.actives.Key)
            {
                foreach (var cell in active.Key.Targets(caster))
                {
                    if (!temp.Contains(cell))
                    {
                        cell.Choosen(caster);
                        temp.Add(cell);
                    }
                }
            }
        }
    }

    public void CellOff(LineCell target, EnemyStructure caster)
    {
        if (target != null)
        {
            if (caster.Behavior.CurrentTarget != null)
            {
                foreach (var active in caster.Behavior.CurrentActives.actives.Key)
                {
                    foreach (var cell in active.Key.Targets(target, active.Key.activeTargets, caster))
                    {
                        cell.Out();
                    }
                }
            }
        }
    }

    public bool IsInRange(LineCell cell)
    {
        Structure caster = startCell.GetStructure();
        if (range.Targets(caster).Contains(cell))
        {
            return true;
        }
        return false;
    }

    public void RangeCellChoice(IfInRange range, Structure caster)
    {
        foreach (var cell in range.Targets(caster))
        {
            cell.ChoosenRange(caster);
        }
    }
    public void RangeCellOut(Structure caster)
    {
        foreach (var cell in caster.cell.row.AllCells)
        {
            cell.Out();
        }
        foreach (var cell in caster.cell.row.OpposeRow.AllCells)
        {
            cell.Out();
        }
    }

}
