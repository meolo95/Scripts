using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public enum RowType { Allies, Enemy}

public class Row : MonoBehaviour
{
    public LineCell[] frontLine;
    public LineCell[] fbLine;
    public LineCell[] backLine;
    public LineCell[] bbLine;

    public RowType rowType;

    //public List<Structure> Front;
    //public List<Structure> Back;

    public event Action TurnStart;
    public event Action TurnEnd;

    public LineCell[][] AllLine;

    public List<LineCell> AllCells = new List<LineCell>();

    public Pair<int, int>[] allXy = new Pair<int, int>[63];

    public Dictionary<LineCell, Structure> PredictedPosition = new Dictionary<LineCell, Structure>();

    
    public void SetCapture(Structure structure)
    {
        PredictedPosition[structure.cell] = structure;
    }
    public void SetPredict(Structure structure, LineCell nextCell)
    {
        if (nextCell == null)
        {
            return;
        }
        // PredictedPosition에서도 동일한 작업 수행
        foreach (var key in PredictedPosition.Keys.ToList())
        {
            if (PredictedPosition[key] == structure)
            {
                PredictedPosition[key] = null;
                break;
            }
        }

        // 새로운 예측 위치 저장

        PredictedPosition[nextCell] = structure;

        //Debug.Log($"[SetPredict] {structure.name} → {nextCell.name}");
    }
    public LineCell GetNextCell(Structure structure)
    {
        foreach (var pair in PredictedPosition)
        {
            if (pair.Value == structure)
            {
                return pair.Key;
            }
        }

        return null;
    }

    //public EffectSO hit;

    public Row OpposeRow;

    public int fn;
    public int bn;

    private void Awake()
    {
        SetUp();
    }
    private void Update()
    {
    }


    public void RowTurnStart()
    {
        TurnStart?.Invoke();
    }
    public void RowTurnEnd()
    {
        TurnEnd?.Invoke();
    }

    public void SetUp()
    {
        AllLine = new LineCell[4][];
        for (int i = 0; i < 4; i++)
        {
            if (i == 0 || i == 2)
            {
                AllLine[i] = new LineCell[fn];
            }
            else
            {
                AllLine[i] = new LineCell[bn];
            }
        }

        for (int i = 0; i < fn; i++)
        {
            frontLine[i].SetUp(0, i, this);
            backLine[i].SetUp(2, i, this);
            AllLine[0][i] = frontLine[i];
            AllLine[2][i] = backLine[i];
        }
        for (int i = 0; i <bn; i++)
        {
            fbLine[i].SetUp(1, i, this);
            bbLine[i].SetUp(3, i, this);
            AllLine[1][i] = fbLine[i];
            AllLine[3][i] = bbLine[i];
        }

        for (int i = 0; i < fn; i++)
        {
            frontLine[i].AddSetUp();
            backLine[i].AddSetUp();
        }
        for (int i = 0; i < bn; i++)
        {
            fbLine[i].AddSetUp();
            bbLine[i].AddSetUp();
        }

        for (int i = 0; i < AllLine.Length; i++)
        {
            for (int j = 0; j < AllLine[i].Length; j++)
            {
                AllCells.Add(AllLine[i][j]);
            }
        }

        foreach (var cell in AllCells)
        {
            PredictedPosition.Add(cell, null);
        }

        for (int i = 0; i < AllCells.Count; i++)
        {
            AllCells[i].sequence = AllCells.Count - 1 - i;
        }

        XYSetUp();





        //EmphasizeSequence();
    }


    public void XYSetUp()
    {
        int count = 0;
        //allXy = new Pair<int, int>[63];
        for (int i = 0; i < 7; i++)
        {
            for (int j = 0; j < 9; j++)
            {

                allXy[count++] = new Pair<int, int>(i - 3, j - 4);

            }
        }
    }


    public void OutStructure(Structure structure)
    {
        foreach (var line in backLine)
        {
            line.ResetStructure(structure);
        }
        foreach (var line in frontLine)
        {
            line.ResetStructure(structure);
        }
        foreach (var line in bbLine)
        {
            line.ResetStructure(structure);
        }
        foreach (var line in fbLine)
        {
            line.ResetStructure(structure);
        }
    }

    public void DeActivate(Structure structure)
    {
        foreach (var line in backLine)
        {
            line.DeActiveStructure(structure);
        }
        foreach (var line in frontLine)
        {
            line.DeActiveStructure(structure);
        }
        foreach (var line in bbLine)
        {
            line.DeActiveStructure(structure);
        }
        foreach (var line in fbLine)
        {
            line.DeActiveStructure(structure);
        }
    }


    public void ResetStructure()
    {
        //Front.Clear();
        //Back.Clear();
        for (int i = 0; i < 4;i++)
        {
            if (i == 0 || i == 2)
            {
                for (int j = 0; j < fn; j++)
                {
                    AllLine[i][j].RemoveStructure();
                }
            }
            else
            {
                for (int j = 0; j < bn; j++)
                {
                    AllLine[i][j].RemoveStructure();
                }
            }
        }
    }

    public void SetSequence()
    {
        if (TurnManager.Instance.turn != ETurn.AlliesTurn || TurnManager.Instance.turn != ETurn.EnemyTurn)
        {
            List<EnemyStructure> eStructures = new List<EnemyStructure>();
            //eStructures.Reverse();
            foreach (var cell in AllCells)
            {
                if (cell.IsActive())
                {
                    if (cell.GetStructure() is EnemyStructure eStructure)
                    {
                        eStructures.Add(eStructure);
                    }
                }
            }
            eStructures.Reverse();

            for (int i = 0; i < eStructures.Count; i++)
            {
                eStructures[i].SetSequence(i + 1);
            }
        }
    }

    public void Capture()
    {

        foreach (var key in PredictedPosition.Keys.ToList())
        {
            PredictedPosition[key] = null;
        }

        foreach (var cell in AllCells)
        {
            if (cell.IsActive())
            {
                SetCapture(cell.GetStructure());
            }
        }
    }

    public void SetNextCell()
    {
        Capture();

        List<EnemyStructure> eStructures = new List<EnemyStructure>();
        //eStructures.Reverse();
        foreach (var cell in AllCells)
        {
            if (cell.IsActive())
            {
                if (cell.GetStructure() is EnemyStructure eStructure)
                {
                    eStructures.Add(eStructure);
                }
            }
        }
        eStructures.Reverse();

        for (int i = 0; i < eStructures.Count; i++)
        {
            eStructures[i].Behavior.SetNextCell();
        }
    }


    public void MoveCellToCell(LineCell start, LineCell end)
    {
        Structure caster = start.GetStructure();
        if (caster.BuffManager.BuffNumber(Buff.Bondage) == 0)
        {
            if (MoveStructure(caster, end.cellIndex.Item1, end.cellIndex.Item2))
            {
                caster.MoveEvent(start, end);
                GlobalEventManager.Instance.OnMove(start, end, caster);
            }
            
        }

    }
    public void MoveCellToCell(LineCell start, int row, int column)
    {
        MoveStructure(start.GetStructure(), row, column);
    }




    #region returnCell



    public List<Structure> GetBlockingTauntStructures(LineCell target)
    {
        List<Structure> result = new();

        // 같은 row면 도발 무시하므로 예외

        if (!target.IsActive())
            return result;

        var buffManager = target.GetStructure().BuffManager;

        if (buffManager.BuffNumber(Buff.Stigma) > 0)
            return result;

        // 은신 상태면 도발과 무관한 차단 → 제외
        if (buffManager.BuffNumber(Buff.Hide) > 0)
            return result;

        // 자신이 도발 중이면 타겟 가능 → 차단 아님
        if (buffManager.BuffNumber(Buff.Taunt) > 0)
            return result;

        // 앞줄에 도발이 있어 차단된 경우만
        foreach (var cell in FrontCells(target, target.cellIndex.Item1))
        {
            if (!cell.IsActive() || cell.GetStructure() == null)
                continue;

            if (cell.GetStructure().BuffManager.BuffNumber(Buff.Taunt) > 0)
            {
                result.Add(cell.GetStructure());
            }
        }

        foreach (var cell in result)
        {
            cell.TauntLine(true);
        }

        return result;
    }

    public void TauntLineOff()
    {
        foreach (var cell in AllCells)
        {
            if (cell.IsActive())
            {
                cell.GetStructure().TauntLine(false);
            }
        }
    }


    public List<LineCell> CellByXY(LineCell cell, Pair<int, int>[] xy)
    {
        List<LineCell> temp = new List<LineCell>();
        foreach (var pos in xy)
        {
            if (cellbyXY(cell, pos.Key, pos.Value) != null)
            {
                temp.Add(cellbyXY(cell, pos.Key, pos.Value));
            }
        }
        return temp;
    }

    public List<LineCell> ActiveCellByXY(LineCell cell, Pair<int, int>[] xy)
    {
        List<LineCell> temp = new List<LineCell>();
        foreach (var pos in xy)
        {
            if (cellbyXY(cell, pos.Key, pos.Value) != null)
            {
                if (cellbyXY(cell, pos.Key, pos.Value).IsActive())
                {
                    temp.Add(cellbyXY(cell, pos.Key, pos.Value));
                }
            }
        }
        return temp;
    }

    public List<LineCell> AllActiveCells()
    {
        List<LineCell> temp = new List<LineCell>();
        foreach (var cell in AllCells)
        {
            if (cell.IsActive())
            {
                temp.Add(cell);
            }
        }
        return temp;
    }

    public LineCell cellbyXY(LineCell cell, int x, int y)
    {

        if (cell.cellIndex.Item1 == 1 || cell.cellIndex.Item1 == 3)
        {
            if (x == -3 || x == -1 || x == 1 || x == 3)
            {
                y--;
            }
        }

        int currentX = cell.cellIndex.Item1;
        int currentY = cell.cellIndex.Item2;

        int newX = currentX + x;
        int newY = currentY + y;

        if (newX < 0 || newY < 0)
        {
            return null;
        }

        if (newX == 0 || newX == 2)
        {
            if (newY < 0 || newY > 2)
            {
                return null;
            }
        }
        else if (newX == 1 || newX == 3)
        {
            if (newY < 0 || newY > 3)
            {
                return null;
            }
        }
        else
        {
            return null;
        }

        return AllLine[newX][newY];
    }

    

    LineCell ExistCell(int x, int y)
    {
        if (x < 0 || y < 0)
        {
            return null;
        }

        if (x == 0 || x == 2)
        {
            if (y < 0 || y > 2)
            {
                return null;
            }
        }
        else if (x == 1 || x == 3)
        {
            if (y < 0 || y > 3)
            {
                return null;
            }
        }
        else
        {
            return null;
        }

        return AllLine[x][y];
    }

    public List<LineCell> FrontCells(int row, int column)
    {
        List<LineCell> temp = new List<LineCell>();
        int x = row;

        if (x == 1 || x == 3)
        {
            for (int i = 0; i < 4; i++)
            {
                if (i == 0 || i == 2)
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                    lineCell = ExistCell(i, column - 1);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
                else
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                if (i == 0 || i == 2)
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
                else
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                    lineCell = ExistCell(i, column + 1);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
            }
        }

        return temp;
    }


    public bool FrontCheck(LineCell cell)
    {
        int x = cell.cellIndex.Item1;
        int column = cell.cellIndex.Item2;
        List<LineCell> temp = new List<LineCell>();

        if (x == 1 || x == 3)
        {
            for (int i = 0; i < 4; i++)
            {
                if (i == 0 || i == 2)
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                    lineCell = ExistCell(i, column - 1);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
                else
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                if (i == 0 || i == 2)
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
                else
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                    lineCell = ExistCell(i, column + 1);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
            }
        }

        foreach (var lineCell in temp)
        {
            if (lineCell.IsActive())
            {
                return true;
            }
        }
        return false;
    }

    public Vector3 FrontPos(LineCell cell)
    {
        if (FrontCells(cell, 4)[0].cellIndex.Item1 == FrontCells(cell, 4)[1].cellIndex.Item1)
        {
            float y = (FrontCells(cell, 4)[0].gameObject.transform.position.y + FrontCells(cell, 4)[1].gameObject.transform.position.y) / 2;
            Vector3 pos = new Vector3(FrontCells(cell, 4)[0].gameObject.transform.position.x, y, FrontCells(cell, 4)[0].gameObject.transform.position.z);
            return pos;
        }
        else
        {
            return FrontCells(cell, 4)[0].gameObject.transform.position;
        }
    }


    public List<LineCell> FrontCells(LineCell cell, int rowLimit)
    {
        List<LineCell> temp = new List<LineCell>();
        if (cell == null)
        {
            Debug.Log("FrontCellsProblem");
            return temp;
        }
        int x = cell.cellIndex.Item1;
        int column = cell.cellIndex.Item2;

        if (x == 1 || x == 3)
        {
            for (int i = 0; i < rowLimit; i++)
            {
                if (i == 0 || i == 2)
                {

                    LineCell lineCell = ExistCell(i, column - 1);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }

                    lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                    
                }
                else
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < rowLimit; i++)
            {
                if (i == 0 || i == 2)
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
                else
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                    lineCell = ExistCell(i, column + 1);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
            }
        }

        return temp;
    }
    public List<LineCell> BackCells(LineCell cell, int rowStart)
    {
        List<LineCell> temp = new List<LineCell>();
        if (rowStart > 3)
        {
            return temp;
        }
        int x = cell.cellIndex.Item1;
        int column = cell.cellIndex.Item2;

        if (x == 1 || x == 3)
        {
            for (int i = 3; i >= rowStart; i--)
            {
                if (i == 0 || i == 2)
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                    lineCell = ExistCell(i, column - 1);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
                else
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
            }
        }
        else
        {
            for (int i = 3; i >= rowStart; i--)
            {
                if (i == 0 || i == 2)
                {
                    LineCell lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
                else
                {
                    LineCell lineCell = ExistCell(i, column + 1);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                    lineCell = ExistCell(i, column);
                    if (lineCell != null)
                    {
                        temp.Add(lineCell);
                    }
                }
            }
        }

        return temp;
    }

    public List<LineCell> CasterFrontAllRows(LineCell cell, int length)
    {
        List<LineCell> temp = new List<LineCell>();
        int reverseX = -cell.cellIndex.Item1 - 1;
        
        for(int i = 1; i < length + 1; i++)
        {
            if (i + reverseX >= 0 && i + reverseX < 4)
            {
                foreach (var linecell in AllLine[i + reverseX])
                {
                    temp.Add(linecell);
                }
            }
        }
        return temp;
    }




    #endregion


    public void PlaceStructure(Structure structure, int row, int column)
    {
        switch (row)
        {
            case 0:
                if (frontLine[column].SetPiece(structure))
                {
                    structure.GetLine(Line.Front);
                }
                break;
            case 1:
                if (fbLine[column].SetPiece(structure))
                {
                    structure.GetLine(Line.Front);
                }
                break;
            case 2:
                if (backLine[column].SetPiece(structure))
                {
                    structure.GetLine(Line.Back);
                }
                break;
            case 3:
                if (bbLine[column].SetPiece(structure))
                {
                    structure.GetLine(Line.Back);
                }
                break;
        }
    }

    public bool MoveStructure(Structure structure, int row, int column)
    {
        switch (row)
        {
            case 0:
                if (frontLine[column].PieceMove(structure))
                {
                    structure.GetLine(Line.Front);
                }
                else
                {
                    return false;
                }
                break;
            case 1:
                if (fbLine[column].PieceMove(structure))
                {
                    structure.GetLine(Line.Front);
                }
                else
                {
                    return false;
                }
                break;
            case 2:
                if (backLine[column].PieceMove(structure))
                {
                    structure.GetLine(Line.Back);
                }
                else
                {
                    return false;
                }
                break;
            case 3:
                if (bbLine[column].PieceMove(structure))
                {
                    structure.GetLine(Line.Back);
                }
                else
                {
                    return false;
                }
                break;
        }
        return true;
    }

    #region LineCellDeco

    public Sequence sequence;

    public void EmphasizeSequence()
    {
        if (sequence != null && sequence.IsPlaying())
        {
            sequence.Kill();
        }

        sequence = DOTween.Sequence();

        float interval = 0.2f;
        //float loopPeriod = 10f;

        List<LineCell> tempCells = AllCells.Reverse<LineCell>().ToList();

        int repeatCount = 1;

        for (int r = 0; r < repeatCount; r++)
        {
            foreach (var cell in tempCells)
            {
                var capturedCell = cell;
                sequence.AppendCallback(() => capturedCell.deco.Emphasize());
                sequence.AppendInterval(interval);
            }

            // 루프 간 살짝 쉬는 시간 (선택)
            sequence.AppendInterval(2f);
        }
        //sequence.AppendInterval(remainingDelay);

        //sequence.SetLoops(-1, LoopType.Restart);
    }


    public void SetUnMovable(int x, int y, bool check)
    {
        ExistCell(x, y).isBlocked = check;
    }
    public void SetUnMovable(LineCell cell, bool check)
    {
        cell.isBlocked = check;
    }

    public List<LineCell> SetDecos(Pair<int, int>[] pairs)
    {
        List<LineCell> temp = new List<LineCell>();

        foreach (var pair in pairs)
        {
            temp.Add(SetDecoReady(pair.Key, pair.Value));
        }

        return temp;
        
    }

    public LineCell SetDecoReady(int x, int y)
    {
        LineCell temp = AllLine[x][y];

        temp.deco.isBlocked = true;

        temp.deco.SetOffAll();

        return temp;
    }

    


    #endregion


    #region LineCellMouse

    LineCell SelectedCell;

    public void PlaceStructure(Structure structure)
    {
        if (SelectedCell.SetPiece(structure))
        {
            switch (SelectedCell.cellIndex.Item1)
            {
                case 0:
                    structure.GetLine(Line.Front);
                    break;
                case 1:
                    structure.GetLine(Line.Front);
                    break;
                case 2:
                    structure.GetLine(Line.Back);
                    break;
                case 3:
                    structure.GetLine(Line.Back);
                    break;
            }
            //structure.GetLine(Line.Back);
        }
    }

    public void PlaceStructure(Structure structure, LineCell selectCell)
    {
        if (selectCell.SetPiece(structure))
        {
            switch (selectCell.cellIndex.Item1)
            {
                case 0:
                    structure.GetLine(Line.Front);
                    break;
                case 1:
                    structure.GetLine(Line.Front);
                    break;
                case 2:
                    structure.GetLine(Line.Back);
                    break;
                case 3:
                    structure.GetLine(Line.Back);
                    break;
            }
            //structure.GetLine(Line.Back);
        }
    }


    public void ChangeCell(Structure structure, LineCell cell)
    {
        Structure temp = SelectedCell.GetStructure();
        temp.cell.RemoveStructure();
        if (cell.SetPiece(temp))
        {
            switch (cell.cellIndex.Item1)
            {
                case 0:
                    temp.GetLine(Line.Front);
                    break;
                case 1:
                    temp.GetLine(Line.Front);
                    break;
                case 2:
                    temp.GetLine(Line.Back);
                    break;
                case 3:
                    temp.GetLine(Line.Back);
                    break;
            }
        }
        PlaceStructure(structure);
    }

    public void PickUp(Structure structure)
    {
        //SelectedStructure = structure;
    }

    public bool CellCheck()
    {
        SelectedCell = OnCell();
        if (TutorialManager.Instance.HasFlag("TutorialSetPlayer"))
        {
            if (SelectedCell != AllLine[1][2])
            {
                return false;
            }
        }
        return SelectedCell != null;
    }
    public bool CellEmptyCheck()
    {

        LineCell cell = OnCell();
        if (TutorialManager.Instance.HasFlag("TutorialSetPlayer"))
        {
            if (cell != AllLine[1][2])
            {
                return false;
            }
        }

        if (cell != null)
        {
            SelectedCell = cell;
            return !cell.IsActive(); // 비활성화(=빈 셀)이면 true
        }

        SelectedCell = null;
        return false;
    }

    public LineCell OnCell()
    {
        for (int i = 0; i < 4; i++)
        {
            if (i == 0 || i == 2)
            {
                for (int j = 0; j < fn; j++)
                {
                    if (AllLine[i][j].isOnCell())
                    {
                        return AllLine[i][j];
                    }
                }
            }
            else if (i == 1 || i == 3)
            {
                for (int j = 0; j < bn; j++)
                {
                    if (AllLine[i][j].isOnCell())
                    {
                        return AllLine[i][j];
                    }
                }
            }
        }
        return null;
    }

    #endregion

    #region LineMosue




    #endregion
}
