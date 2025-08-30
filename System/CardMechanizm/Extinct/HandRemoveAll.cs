using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "HandRemoveAll", menuName = "AbActive/Card/HandRemoveAll")]
public class HandRemoveAll : AbActive
{
    public override void Activate(int num)
    {
        CardManager.Instance.DeleteAllHand();
    }
}
