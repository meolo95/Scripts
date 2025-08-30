using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "Bandage", menuName = "ItemSO/Bandage")]
public class Bandage : BasicItem
{
    public override void Active()
    {
        PlayerManager.Instance.PlayerHpManu(input);
    }
}
