using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "HandRemoveRandom", menuName = "AbActive/Card/HandRemoveRandom")]
public class HandRemoveRandom : AbActive
{
    public override void Activate(int num)
    {
        CardManager.Instance.DeleteRandomHand();
    }
}
