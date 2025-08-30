using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "ActivesByChance", menuName = "AbActive/ActivesByChance")]
public class ActivesByChance : AbActive
{
    [SerializeField] AbActive[] actives;

    public override void Activate(int num, Structure caster)
    {

        int index = Utils.GetRandomIndex(0, actives.Length);

        actives[index].Activate(num, caster);

    }

}
