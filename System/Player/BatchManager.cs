using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.UI.Image;

public class BatchManager : MonoBehaviour
{
    public static BatchManager Instance;
    //[SerializeField] BoxCollider2D Allies;
    //[SerializeField] BoxCollider2D Enemy;

    public AlliesBatch[] batches;

    bool isAlliesLine = true;

    bool isDrag;

    public UIBasic batchPanel;

    public Row AlliesRow;

    public UIBasic batchWarning;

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

    private void Update()
    {
        //DetectBatchArea();

        if (isDrag)
        {
            Drag();
        }
    }

    public bool IsDraging()
    {
        return isDrag;
    }

    public void BattleStart()
    {
        batchPanel.Close(0f, -300f, 0.7f);
        SetCachedBatch(PlayerManager.Instance.FriendlyStructures);
    }


    public void BattleReady(List<FriendlyStructure> fStructures)
    {
        batchPanel.Open(0f, -300f, 0.7f);

        foreach (var batch in batches)
        {
            batch.Setup();
        }
        batches[0].SetStructure(PlayerManager.Instance.pStructure);
        batches[0].PortraitSet(PlayerManager.Instance.currentPlayer.portrait);
        if (BeforeBatch.ContainsValue(PlayerManager.Instance.pStructure))
        {
            batches[0].Used();
        }
        SetAutoBatch();
        for (int i = 0; i < fStructures.Count; i++)
        {
            batches[i + 1].SetStructure(fStructures[i]);
            batches[i + 1].PortraitSet(fStructures[i].property.portrait);
            if (BeforeBatch.ContainsValue(fStructures[i]))
            {
                batches[i + 1].Used();
            }
        }
    }

    Dictionary<LineCell, Structure> BeforeBatch = new Dictionary<LineCell, Structure>();

    public void EraseFromBB(Structure structure)
    {
        foreach (var pair in BeforeBatch)
        {
            if (pair.Value == structure)
            {
                Debug.Log("ItIsSame");
            }
        }

        var keyToRemove = BeforeBatch.FirstOrDefault(pair => pair.Value == structure).Key;
        if (keyToRemove != null)
        {
            BeforeBatch.Remove(keyToRemove);
            Debug.Log("Removed");
        }
    }
    public void SetCachedBatch(List<Structure> FriendlyStructures)
    {
        BeforeBatch.Clear();
        foreach (var structure in FriendlyStructures)
        {
            BeforeBatch[structure.cell] = structure;
        }
    }
    public void SetAutoBatch()
    {
        foreach (var pair in BeforeBatch)
        {
            AlliesRow.PlaceStructure(pair.Value, pair.Key);
            PlayerManager.Instance.SetField(pair.Value);
        }
    }

    public Pair<int, int> GetCoordinate(Structure structure)
    {
        foreach (var pair in BeforeBatch)
        {
            if (pair.Value == structure)
            {
                var cellIndex = pair.Key.cellIndex;
                return new Pair<int, int>(cellIndex.Item1, cellIndex.Item2);
            }
        }

        // 못 찾으면 (-1, -1) 리턴 (에러 상황 대비)
        return new Pair<int, int>(-1, -1);
    }


    public void PlaceLoadedStructure(Structure structure, Pair<int, int> coordinate)
    {
        if (coordinate == null)
        {
            Debug.Log("Coordinate Null");
            return;
        }

        if (coordinate.Key == -1 && coordinate.Value == -1)
        {
            return;
        }


        LineCell targetCell = AlliesRow.AllLine[coordinate.Key][coordinate.Value];

        BeforeBatch[targetCell] = structure;
    }



    void DetectBatchArea()
    {
        //if (Allies.bounds.Contains(Camera.main.ScreenToWorldPoint(Input.mousePosition)))
        //{
            //isAlliesLine = true;
        //}
        //else
        //{
            //isAlliesLine = false;
        //}
    }


    #region BatchMouse
    AlliesBatch SelectedBatch;

    public void BatchMouseEnter(AlliesBatch batch)
    {
        if (!isDrag)
        {
        }
    }
    public void BatchMouseExit(AlliesBatch batch)
    {
    }
    public void BatchMouseDown(AlliesBatch batch)
    {
        if (!isDrag)
        {
            isDrag = true;
            SelectedBatch = batch;
        }
    }
    public void BatchMouseUp(AlliesBatch batch)
    {
        if (isDrag)
        {
            if (AlliesRow.CellEmptyCheck())
            {
                if (SelectedBatch.structure.structureType != StructureType.Player)
                {
                    if (!PlayerManager.Instance.IsEnoughField())
                    {
                        batchWarning.OpenThenClose(0f, 0f, 0.5f, 2f);
                        AudioManager.Instance.Play("TargetBlock");
                        isDrag = false;
                        batch.MoveNow();
                        return;
                    }
                }

                isDrag = false;
                AlliesRow.PlaceStructure(batch.structure);
                //batch.move.MoveNow(batch.originTrs);
                //batch.Used();
                PlayerManager.Instance.SetField(batch.structure);
                AudioManager.Instance.Play("BatchSet");
                batch.Used();
                
            }
            else
            {
                isDrag = false;
                batch.MoveNow();
            }
        }
    }

    public void BatchMouseUp(LineCell cell)
    {
        if (isDrag)
        {
            if (AlliesRow.CellEmptyCheck())
            {

                Debug.Log("CellEmpthCheck01");

                isDrag = false;
                AlliesRow.PlaceStructure(SelectedBatch.structure);
                //batch.move.MoveNow(batch.originTrs);
                //batch.Used();
                PlayerManager.Instance.SetField(SelectedBatch.structure);
                AudioManager.Instance.Play("BatchSet");
                SelectedBatch.Used();
            }
            else
            {
                if (AlliesRow.CellCheck())
                {
                    Debug.Log("CellEmpthCheck02");
                    isDrag = false;
                    AlliesRow.ChangeCell(SelectedBatch.structure, cell);
                    PlayerManager.Instance.SetField(SelectedBatch.structure);
                    AudioManager.Instance.Play("BatchSet");
                    SelectedBatch.structure.gameObject.SetActive(true);
                    SelectedBatch.Used();
                }
                else
                {
                    Debug.Log("CellEmpthCheck03");
                    isDrag = false;
                    SelectedBatch.MoveNow();
                }
            }
        }
    }


    public void CellClick(Structure structure)
    {
        foreach (var batch in batches)
        {
            if (batch.structure == structure)
            {
                TutorialManager.Instance.ExecuteFlag("AlliesTipOn", structure);
                isDrag = true;

                SelectedBatch = batch;
                batch.gameObject.transform.position = Utils.MousePosOnZero();
                batch.gameObject.SetActive(true);
                batch.SetInteractable(false);
                AudioManager.Instance.Play("BatchClick");
                break;
            }
        }
    }
    public void CellUp(LineCell cell)
    {
        Debug.Log("BatchMouseUpInClick");
        BatchMouseUp(cell);
    }


    void Drag()
    {
        SelectedBatch.MoveTo(Input.mousePosition);
    }
    #endregion
}
