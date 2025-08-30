using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;


[System.Serializable]
[CreateAssetMenu(fileName = "EnemyList", menuName = "Scriptable Object/EnemyList")]
public class EnemyList : ScriptableObject
{
    public List<EnemyGroup> enemyProperties;

    [SerializeField] int startIndex;

    public void OnValidate()
    {

        for (int i = 0; i < enemyProperties.Count; i++)
        {
            //enemyProperties[i].groupID = startIndex + i;
        }

    }
}
