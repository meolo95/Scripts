using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "ReShuffle", menuName = "AbActive/ReShuffle")]
public class ReShuffle : AbActive
{
    public override void Activate(int num)
    {
        CardManager.Instance.ReShuffle();

    }
}
