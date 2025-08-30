using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
//using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;



public class LineCell : MonoBehaviour
{
    private Structure placedStructure;

    public Tuple<int, int> cellIndex;

    public SpriteRenderer cellRenderer;

    public List<LineCell> Neighbors = new List<LineCell>();

    public Row row;

    public Transform truePos;

    public CellDeco deco;

    public int sequence;

    private bool ac;

    public bool isActive
    {
        get
        {
            return ac;
        }
        set
        {
            ac = value;
            if (ac == false)
            {
                if (!CardManager.Instance.isSpellCard)
                {
                    if (!CardManager.Instance.isDrag)
                    {
                        Out();
                    }
                    CardManager.Instance.TargetMouseExit();
                    Negotiation.Instance.TargetMouseExit(this);
                    //LookOut();
                    //TooltipOff();
                }
                TooltipOff();
            }
        }
    }



    private void Awake()
    {
        //linedraw = new LineDraw(line, Vector3.up);
        //targetM = new TargetMark(targetObject);
        linedraw.SetColor(true);
        deco.AwakeSetup();
        //render = GetComponent<Renderer>();
        
    }


    public void SetUp(int rowIndex, int columnIndex, Row row)
    {
        this.row = row;
        cellIndex = new Tuple<int, int>(rowIndex, columnIndex);
        GlobalEventManager.Instance.BattleEnd += () => CellOut();


        deco.SetFB(rowIndex);
    }

    public void AddSetUp()
    {
        GetNeighborCells();
    }

    public void GetNeighborCells()
    {
        AddIfNotNull(row.cellbyXY(this, 0, -1));
        AddIfNotNull(row.cellbyXY(this, 0, 1));
        AddIfNotNull(row.cellbyXY(this, -1, 0));
        AddIfNotNull(row.cellbyXY(this, -1, 1));
        AddIfNotNull(row.cellbyXY(this, 1, 0));
        AddIfNotNull(row.cellbyXY(this, 1, 1));
    }
    
    void AddIfNotNull(LineCell cell)
    {
        if (cell != null)
        {
            //Debug.Log(cellIndex.Item1 + cellIndex.Item2 + " of " + "Negibor : " + cell.cellIndex.Item1 + cell.cellIndex.Item2);
            Neighbors.Add(cell);
        }
    }

    public bool IsIsolated()
    {
        foreach (var neighbor in Neighbors)
        {
            if (neighbor.IsActive())
            {
                //Debug.Log(cellIndex.Item1 + cellIndex.Item2 + " of " + "Active Negibor : " + neighbor.cellIndex.Item1 + neighbor.cellIndex.Item2);
                return false;
            }
        }

        return true;
    }



    public void CellOut()
    {
        if (!CardManager.Instance.isSpellCard)
        {
            if (!CardManager.Instance.isDrag)
            {
                Out();
            }
            CardManager.Instance.TargetMouseExit();
            Negotiation.Instance.TargetMouseExit(this);
            //LookOut();
            //TooltipOff();
        }
        CellTaker.Instance.OnExitCell(this);
        TooltipOff();
    }

    public void ResetStructure(Structure structure)
    {
        if (placedStructure == structure)
        {
            RemoveStructure();
        }
    }
    public void DeActiveStructure(Structure structure)
    {
        if (placedStructure == structure)
        {
            isActive = false;
            TooltipOff();
            row.SetSequence();
        }
    }

    public bool TauntCheck(LineCell cell)
    {
        if (cell.row == row)
        {
            return true;
        }

        if (IsActive())
        {
            

            if(placedStructure.BuffManager.BuffNumber(Buff.Stigma) != 0)
            {
                return true;
            }

            if(placedStructure.BuffManager.BuffNumber(Buff.Hide) != 0)
            {
                return false;
            }

            if(placedStructure.BuffManager.BuffNumber(Buff.Taunt) != 0)
            {
                return true;
            }
        }

        foreach (var tempcell in row.FrontCells(this, cellIndex.Item1))
        {
            if (tempcell.IsActive())
            {
                if (tempcell.placedStructure.BuffManager.BuffNumber(Buff.Taunt) != 0)
                {
                    return false;
                }
            }
        }
        return true;
    }




    public void SetOrder(Structure structure)
    {
        structure.rendering.Ordering(cellIndex.Item2 + 4 - cellIndex.Item1);
    }


    public bool SetPiece(Structure structure)
    {
        if (placedStructure == null)
        {
            placedStructure = structure;
            placedStructure.transform.position = gameObject.transform.position;
            placedStructure.SetCell(this);
            SetOrder(structure);
            isActive = true;
            row.SetSequence();
            if (TurnManager.Instance.turn == ETurn.Myturn)
            {
                if (structure is PlayerStructure)
                {
                    row.SetPredict(structure, this);
                }

                if (structure is EnemyStructure enemy)
                {
                    enemy.Behavior.SetNextCell();
                }
            }
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool PieceMove(Structure structure)
    {
        if (!IsActive())
        {
            structure.cell.RemoveStructure();
            RemoveStructure();
            placedStructure = structure;
            Structure MS = placedStructure;
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => SetObject(MS), 0.4f);
            placedStructure.SetCell(this);
            isActive = true;
            row.SetSequence();
            if (TurnManager.Instance.turn == ETurn.Myturn)
            {
                if (structure is PlayerStructure)
                {
                    row.SetPredict(structure, this);
                }

                if (structure is EnemyStructure enemy)
                {
                    enemy.Behavior.SetNextCell();
                }
            }
            return true;
        }
        else
        {
            int gravityP = placedStructure.MaxHp / 4;
            int gravityS = structure.MaxHp / 4;
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => SetObjectFailed(structure), 0.4f);
            placedStructure.GetDemage(gravityS);
            structure.GetDemage(gravityP);
            return false;
        }
    }

    public void SetObject(Structure structure)
    {
        structure.transform.DOMove(gameObject.transform.position, 0.4f).SetEase(Ease.Unset);
        SetOrder(structure);
        AudioManager.Instance.Play("Move");
    }
    
    public void SetObjectFailed(Structure structure)
    {
        Vector3 temp = structure.gameObject.transform.position;
        structure.transform.DOMove(gameObject.transform.position, 0.2f).SetEase(Ease.Unset).OnComplete(() =>
        {
            //row.hit.Excute(structure, structure);

            VFXObjectPool.Instance.VFXPull("NormalImpact01", structure, 0f, 3f);
            CameraZoomIn.Instance.Shake(0.05f, 0.3f);
            structure.transform.DOMove(temp, 0.15f).SetEase(Ease.OutElastic);
        });
    }

    public bool IsActive()
    {
        if (isActive)
        {
            return true;
        }
        else
        {
            return false;
        }
    }


    public bool isBlocked = false;
    public bool IsMovable()
    {
        if (isBlocked)
        {
            return false;
        }

        if (placedStructure == null)
        {
            return true;
        }
        if (!isActive)
        {
            return true;
        }
        return false;
    }

    public bool IsMovablePredict(LineCell cell)
    {
        List<EnemyStructure> eStructures = new List<EnemyStructure>();
        //eStructures.Reverse();


        if (IsActive())
        {

            if (sequence > cell.sequence)
            {
                //Debug.Log($"[Blocked] {this.name} ¡æ by seq check against {cell.name} (this: {sequence}, caster: {cell.sequence})");
                return false;
            }


            if (placedStructure.structureType == StructureType.Player)
            {
                //Debug.Log($"[Blocked] {this.name} ¡æ by player block");
                return false;
            }
        }

        if (row.PredictedPosition[this] != null)
        {
            //Debug.Log($"[Blocked] {this.name} ¡æ already predicted");
            return false;
        }
        //Debug.Log($"[Check] {cell.name} °Ë»ç: {this.name} (seq {this.sequence}) / caster seq: {cell.sequence}");

        return true;

    }

    public Structure GetStructure()
    {
        return placedStructure;
    }

    public Structure RemoveStructure()
    {
        if (placedStructure != null)
        {
            Structure temp = placedStructure;
            TooltipOff();
            CellTaker.Instance.OnExitCell(this);
            placedStructure.ResetCell();
            //placedStructure.transform.SetParent(null);
            placedStructure = null;
            isActive = false;
            row.SetSequence();
            return temp;
        }
        return null;
    }




    public void Choosen()
    {
        deco.state |= CellState.black;
    }

    public void Choosen(Structure caster)
    {
        if (caster.cell.row == row)
        {
            deco.state |= CellState.blue;
        }
        else
        {
            deco.state |= CellState.red;
        }
    }
    
    public void ChoosenRange(Structure caster)
    {
        if (caster.cell.row == row)
        {
            deco.state |= CellState.green;
        }
        else
        {
            deco.state |= CellState.pink;
        }
    }

    public void Out()
    {
        deco.state = CellState.none;
    }

    private void Update()
    {
        deco.Update();

        OnMouseRightUp();


        if (isDrag && Input.GetMouseButtonUp(0))
        {
            isDrag = false;
            OnMouseUpByStructure();
        }

    }

    


    

    public bool isOnCell()
    {
        return gameObject.GetComponent<PolygonCollider2D>().bounds.Contains(Utils.MousePosOnZero());
    }

    #region OnMouse

    bool IsOn;
    bool IsLookTarget;


    public virtual void OnMouseEnter()
    {
        if (BehaviorCommand.Instance.isOverSee)
        {
            return;
        }

        IsOn = true;
        IsLookTarget = true;

        if (BatchManager.Instance.IsDraging())
        {
            Choosen();
        }

        if (!EventSystem.current.IsPointerOverGameObject())
        {
            CellTaker.Instance.OnEnterCell(this);


            if (!CardManager.Instance.isSpellCard)
            {
                row.GetBlockingTauntStructures(this);

                CardManager.Instance.TargetMouseEnter(this);

                if (!CardManager.Instance.isSpellCard)
                {
                    //CardManager.Instance.TargetMouseOver(this);
                    //AiStructureLookTarget();

                    if (placedStructure != null)
                    {
                        if (IsActive())
                        {
                            TooltipOn();
                        }
                    }
                }
            }
        }
    }

    public virtual void OnMouseOver()
    {
        if (BehaviorCommand.Instance.isOverSee)
        {
            return;
        }

        if (!EventSystem.current.IsPointerOverGameObject())
        {
            CellTaker.Instance.OnOverCell(this);

            if (!CardManager.Instance.isSpellCard)
            {
                //CardManager.Instance.TargetMouseOver(this);
                //AiStructureLookTarget();

                if (!CardManager.Instance.isDrag)
                {
                    Choosen();
                }
                if (placedStructure != null)
                {
                    placedStructure.rendering.OrderUp();
                    placedStructure.TauntLine(true);

                    if (IsActive())
                    {
                        Negotiation.Instance.TargetMouseOver(this);
                        //TooltipOn();
                        if (IsLookTarget)
                        {
                            IsLookTarget = false;
                        }
                    }
                }
            }
        }

        OnMouseRightDown();
        
    }

    public virtual void OnMouseExit()
    {
        if (BehaviorCommand.Instance.isOverSee)
        {
            return;
        }

        IsLookTarget = false;
        CellTaker.Instance.OnExitCell(this);
        if (!EventSystem.current.IsPointerOverGameObject())
        {

            if (!CardManager.Instance.isSpellCard)
            {
                if (!CardManager.Instance.isDrag)
                {
                    Out();
                }

                if (placedStructure != null)
                {
                    placedStructure.rendering.OrderDown();
                    placedStructure.TauntLine(false);
                }

                CardManager.Instance.TargetMouseExit();
                Negotiation.Instance.TargetMouseExit(this);
                row.TauntLineOff();
                //LookOut();
                //TooltipOff();
            }
            TooltipOff();
        }
        else
        {
            Out();
            row.TauntLineOff();
            //TooltipOff();
        }
        IsOn = false;



    }

    public bool isClick;
    public void OnMouseDown()
    {
        if (BehaviorCommand.Instance.isOverSee)
        {
            return;
        }

        CellTaker.Instance.OnDownCell(this);

        if (TurnManager.Instance.turn == ETurn.ReadyTurn)
        {

            if (placedStructure != null)
            {
                if (placedStructure.structureType != StructureType.Enemy)
                {
                    isClick = true;
                    BatchManager.Instance.CellClick(placedStructure);
                    PlayerManager.Instance.FieldOut(placedStructure);
                }
            }
        }
    }
    public void OnMouseUp()
    {
        if (BehaviorCommand.Instance.isOverSee)
        {
            return;
        }

        CellTaker.Instance.OnUpCell(this);

        if (TurnManager.Instance.turn == ETurn.ReadyTurn)
        {
            if (isClick)
            {
                Debug.Log("CellOnMouseUpInClick");
                isClick = false;
                BatchManager.Instance.CellUp(this);
            }
        }
    }



    bool isDrag;
    public void OnMouseDownByStructure()
    {
        if (BehaviorCommand.Instance.isOverSee)
        {
            return;
        }

        CellTaker.Instance.OnDownCell(this);

        if (TurnManager.Instance.turn == ETurn.ReadyTurn)
        {

            if (placedStructure != null)
            {
                if (placedStructure.structureType != StructureType.Enemy)
                {
                    isClick = true;
                    isDrag = true;
                    BatchManager.Instance.CellClick(placedStructure);
                    PlayerManager.Instance.FieldOut(placedStructure);
                }
            }
        }
    }


    private void OnMouseUpByStructure()
    {
        if (BehaviorCommand.Instance.isOverSee)
        {
            return;
        }

        CellTaker.Instance.OnUpCell(this);

        if (TurnManager.Instance.turn == ETurn.ReadyTurn)
        {
            if (isClick)
            {
                Debug.Log("CellOnMouseUpInClick");
                isClick = false;
                BatchManager.Instance.CellUp(this);
            }
        }
    }


    bool isRightClicked;
    public void OnMouseRightDown()
    {
        if (BehaviorCommand.Instance.isOverSee)
        {
            return;
        }

        if (Input.GetMouseButtonDown(1))
        {
            isRightClicked = true;
            CellTaker.Instance.OnRDownCell(this);
        }
    }

    public void OnMouseRightUp()
    {
        if (BehaviorCommand.Instance.isOverSee)
        {
            return;
        }

        if (isRightClicked)
        {
            if (Input.GetMouseButtonUp(1))
            {
                CellTaker.Instance.OnRUpCell(this);
                isRightClicked= false;
            }
        }
    }

    #endregion


    //LineCell targetCell;
    //List<LineCell> TargetCells;
    //public LineRenderer line;
    public LineDraw linedraw;
    public LineDraw linedrawG;

    public LineDraw dottedLine;

    public LineDraw dottedLineG;
    //TargetMark targetM;
    public GameObject targetObject;

    public void SelectCell(bool check)
    {
        deco.SetSelect(check);
    }
    public void MeleeCell(bool check)
    {
        deco.SetMelee(check);
    }
    #region Celldeco

    public void SetSelect(bool check)
    {
        deco.SetSelect(check, true);
    }
    public void SetMelee(bool check)
    {
        deco.SetMelee(check, true);
    }
    public void SetOnMark(bool check)
    {
        //deco.SetColor(state, true);
        deco.OnMarkOn(check);
    }
    public void SetFront(bool check)
    {
        deco.FrontMarkOn(check);
    }

    public void SetDecoFree()
    {
        deco.isBlocked = false;
    }

    #endregion


    public void LookReset()
    {
        if (IsOn)
        {
            CellTaker.Instance.OnExitCell(this);
            IsLookTarget = true;
        }
    }



    public void TooltipOn()
    {
        if (TurnManager.Instance.turn != ETurn.ReadyTurn)
        {
            List<TooltipContent> contents = new List<TooltipContent>();

            placedStructure.BuffUIOn(true);

            if (placedStructure is EnemyStructure enemyStructure)
            {
                enemyStructure.TagSet(true);

                TooltipContent behaviorContent = enemyStructure.Behavior.Description();

                behaviorContent.bType = enemyStructure.isEnemy
                ? BehaviorType.Enemy
                : BehaviorType.Ally;

                contents.Add(behaviorContent);

                if (enemyStructure.IsEquipped())
                {
                    contents.AddRange(enemyStructure.relicPieceInven.equippedRelic.tooltip());
                }
            }
            else
            {
            }
            
            contents.AddRange(placedStructure.BuffManager.ReturnToolTips());

            if (cellIndex.Item1 <= 1)
            {
                if (row.rowType == RowType.Allies)
                {
                    ToolTipManager.Instance.ShowTooltip(contents, gameObject.transform, 1.3f, false);
                }
                else
                {
                    ToolTipManager.Instance.ShowTooltip(contents, gameObject.transform, -0.3f, false);
                }
            }
            else
            {
                ToolTipManager.Instance.ShowTooltip(contents, gameObject.transform, false);
            }

            ToolTipManager.Instance.UpTooltipDescriptionCheck(contents);
        }
        else
        {
            List<TooltipContent> contents = new List<TooltipContent>();

            placedStructure.BuffUIOn(true);

            if (placedStructure is EnemyStructure enemyStructure)
            {
                enemyStructure.TagSet(true);
                if (enemyStructure.IsEquipped())
                {
                    contents.AddRange(enemyStructure.relicPieceInven.equippedRelic.tooltip());
                }
            }
            contents.AddRange(placedStructure.BuffManager.ReturnToolTips());


            if (cellIndex.Item1 <= 1)
            {
                if (row.rowType == RowType.Allies)
                {
                    ToolTipManager.Instance.ShowTooltip(contents, gameObject.transform, 1.3f, false);
                }
                else
                {
                    ToolTipManager.Instance.ShowTooltip(contents, gameObject.transform, -0.3f, false);
                }
            }
            else
            {
                ToolTipManager.Instance.ShowTooltip(contents, gameObject.transform, false);
            }

            ToolTipManager.Instance.UpTooltipDescriptionCheck(contents);
        }
    }


    public void TooltipOff()
    {
        if (placedStructure != null)
        {
            placedStructure.BuffUIOn(false);

            if (placedStructure is EnemyStructure enemyStructure)
            {
                enemyStructure.TagSet(false);
            }
        }
        ToolTipManager.Instance.HideAllTooltip();
    }


    public void SetTauntLine()
    {

    }

}
