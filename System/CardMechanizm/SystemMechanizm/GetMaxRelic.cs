using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "GetMaxRelic", menuName = "AbActive/System/GetMaxRelic")]
public class GetMaxRelic : AbActive
{
    [SerializeField] int activeKey;
    public override void Activate(int num)
    {
        RelicsManager.Instance.AddMaxRelicCount(num, activeKey);
    }

}