using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "MoneyPot", menuName = "ItemSO/MoneyPot")]
public class MoneyPot : BasicItem
{
    public override void Active()
    {
        StageManager.Instance.Moneys.MoneySet(input);
    }
}
