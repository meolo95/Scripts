using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


[CreateAssetMenu(fileName = "EnemyGroup", menuName = "Scriptable Object/EnemyGroup")]
public class EnemyGroup : ScriptableObject
{
    public int groupID;


    public EnemyRow[] enemyGrids = new EnemyRow[]
    {
        new EnemyRow { enemies = new EnemyProperty[3] },
        new EnemyRow { enemies = new EnemyProperty[4] },
        new EnemyRow { enemies = new EnemyProperty[3] },
        new EnemyRow { enemies = new EnemyProperty[4] }
    };

    public int sumValue;

    public void OnValidate()
    {
#if UNITY_EDITOR
        sumValue = GetMargin();
        EditorUtility.SetDirty(this);
#endif
    }

    public int GetMargin()
    {
        int sum = 0;

        foreach (var row in enemyGrids)
        {
            foreach (var enemy in row.enemies)
            {
                if (enemy == null) continue;

                sum += enemy.Value;
            }
        }

        return sum;
    }
}


[Serializable]
public class EnemyRow
{
    public EnemyProperty[] enemies;
}


