using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class BasicItem : TarkovData
{
    public Sprite sprite;
    public int itemNumber;
    public new string name;
    public string description;
    public int input;

    public virtual void Active()
    {
        
    }
}
