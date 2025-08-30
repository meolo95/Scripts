using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;

public class Resource : MonoBehaviour
{
    public LoadOutManager LO;
    public LoadOut loadOut;

    //public event Action<int> maxCapChange;
    //public event Action<int> capChange;


    public int maxCapacity 
    { 
        get 
        {
            AllTextSetup(maxVT, loadOut.TMaxCap);
            return loadOut.TMaxCap; 
        } 
        set 
        { 
            loadOut.maxCap = value;
            //maxCapChange?.Invoke(value);
            AllTextSetup(maxVT, loadOut.TMaxCap);
        } 
    }

    public void Add()
    {
        AllTextSetup(maxVT, loadOut.TMaxCap);
        AllTextSetup(currentVT, loadOut.cap);
    }

    public int capacity 
    {
        get
        { 
            AllTextSetup(currentVT, loadOut.cap);
            return loadOut.cap;
        }
        set 
        {
            loadOut.cap = value;
            //capChange?.Invoke(value);
            AllTextSetup(currentVT, loadOut.cap);
        } 
    }

    public TextMeshProUGUI[] maxVT;
    public TextMeshProUGUI[] currentVT;


    



    public UIBasic Enters;
    public UIBasic RelicEnters;
    public UIBasic EnemyEnters;




    public void ResetLO()
    {
        loadOut.LOReset();
        
        Add();
    }

    void AllTextSetup(TextMeshProUGUI[] texts, int input)
    {
        foreach (var text in texts)
        {
            text.text = input.ToString();
        }
    }

    public void TextSetup()
    {
        foreach (var text in maxVT)
        {
            text.text = loadOut.maxCap.ToString();
        }

        foreach (var text in currentVT)
        {
            text.text = loadOut.cap.ToString();
        }
    }
}
