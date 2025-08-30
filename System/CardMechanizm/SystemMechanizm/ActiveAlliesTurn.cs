using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "ActiveAlliesTurn", menuName = "AbActive/System/ActiveAlliesTurn")]
public class ActiveAlliesTurn : AbActive
{
    public bool isEnd;
    public override void Activate(int num)
    {
        if (isEnd)
        {
            GlobalEventManager.Instance.OnAlliesTurnEnd();
        }
        else
        {
            GlobalEventManager.Instance.OnAlliesTurnStart();
        }
    }

}