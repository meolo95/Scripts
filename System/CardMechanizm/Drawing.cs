using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "Drawing", menuName = "AbActive/Drawing")]
public class Drawing : AbActive
{
    public override void Activate(int num, Structure caster)
    {
        CardManager.Instance.DrawCards(num);
    }

}
