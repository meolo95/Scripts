using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Pair<TKey, TValue>
{
    public TKey Key;
    public TValue Value;

    public Pair(TKey key, TValue value)
    {
        this.Key = key;
        this.Value = value;
    }
}

[System.Serializable]
public class Triple<TKey, TValue, TThird>
{
    public TKey Key;
    public TValue Value;
    public TThird Third;

    public Triple(TKey key, TValue value, TThird third)
    {
        this.Key = key;
        this.Value = value;
        this.Third = third;
    }
}