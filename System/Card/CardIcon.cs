using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardIcon
{
    public GameObject MRFrame;
    public GameObject elementFrame;

    public GameObject[] MRIcons;
    public GameObject[] elementIcons;

    public GameObject[] MROutline;

    public void SetUp(int MRIndex, int elementIndex)
    {
        foreach (var item in MRIcons)
        {
            item.SetActive(false);
        }
        foreach (var item in elementIcons)
        {
            item.SetActive(false);
        }

        if (MRIndex != 2)
        {
            MRFrame.SetActive(true);
            MRIcons[MRIndex].SetActive(true);
        }
        else
        {
            MRFrame.SetActive(false);
        }

        if (elementIndex != -1)
        {
            elementFrame.SetActive(true);
            elementIcons[elementIndex].SetActive(true);
        }
        else
        {
            elementFrame.SetActive(false);
        }
    }

    public void MRIconEmphasize(int index)
    {
        foreach (var item in MROutline)
        {
            item.SetActive(false);
        }

        if (index == 2)
        {
            return;
        }

        MROutline[index].SetActive(true);
    }
}
