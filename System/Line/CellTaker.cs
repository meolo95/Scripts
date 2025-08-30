using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CellTaker : MonoBehaviour
{
    public static CellTaker Instance;

    public event Action<LineCell> EnterCell;
    public event Action<LineCell> OverCell;
    public event Action<LineCell> ExitCell;

    public event Action<LineCell> DownCell;
    public event Action<LineCell> UpCell;

    public event Action<LineCell> RDownCell;
    public event Action<LineCell> RUpCell;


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

    public void OnEnterCell(LineCell cell)
    {
        EnterCell?.Invoke(cell);
    }
    public void OnOverCell(LineCell cell)
    {
        OverCell?.Invoke(cell);
    }
    public void OnExitCell(LineCell cell)
    {
        ExitCell?.Invoke(cell);
    }

    public void OnDownCell(LineCell cell)
    {
        DownCell?.Invoke(cell);
    }

    public void OnUpCell(LineCell cell)
    {
        UpCell?.Invoke(cell);
    }

    public void OnRDownCell(LineCell cell)
    {
        RDownCell?.Invoke(cell);
    }
    public void OnRUpCell(LineCell cell)
    {
        RUpCell?.Invoke(cell);
    }
}
