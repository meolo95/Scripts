using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SpriteToolTip : MonoBehaviour
{

    public UICells[] uiCells;

    public void Getter(Pair<int, int>[] xy)
    {
        foreach (var cell in uiCells)
        {
            cell.Set(true, xy);
        }
    }
    
    public void SetOff()
    {
        foreach (var cell in uiCells)
        {
            cell.Set(false);
        }
    }
}
