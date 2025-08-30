using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StructureManager : MonoBehaviour
{
    public GameObject FrontLine;
    public GameObject BackLine;

    public GameObject MiddleStructure;
    public Structure middle;

    //public List<Structure> FrontS = new List<Structure>();
    //public List<Structure> BackS = new List<Structure>();

    //public List<LineCell> Frontcells = new List<LineCell>();
    //public List<LineCell> Backcells = new List<LineCell>();

    public Row row;

    public void SetLine(Structure structure)
    {
        structure.gameObject.SetActive(true);
    }

    public void ClearLine()
    {
        row.ResetStructure();
    }
    
}
