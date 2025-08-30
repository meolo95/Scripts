using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "ReLoad", menuName = "AbActive/ReLoad")]
public class ReLoad : AbActive
{

    public override void Activate(int num)
    {
        int count = CardManager.Instance.AbandonAll(true);
        CardManager.Instance.DrawCards(count);
    }
}
