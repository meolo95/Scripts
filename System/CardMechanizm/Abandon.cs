using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Abandon", menuName = "AbActive/Card/Abandon")]
public class Abandon : AbActive
{
    public override void Activate(int num)
    {
        CardManager.Instance.Abandon(num);
    }
}
