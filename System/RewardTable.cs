using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TierTable
{
    public int[] tier;
}

[System.Serializable]
[CreateAssetMenu(fileName = "RewardTable", menuName = "Table/RewardTable")]
public class RewardTable : ScriptableObject
{
    public TierTable[] table;
}
