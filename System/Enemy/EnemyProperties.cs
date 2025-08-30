using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "EnemyProperties", menuName = "Scriptable Object/EnemyProperties")]
public class EnemyProperties : ScriptableObject
{
    public EnemyProperty[] enemyProperty;

    [SerializeField] Sprite emptySprite;

    private void OnValidate()
    {
        for (int i = 0; i < enemyProperty.Length; i++)
        {
#if UNITY_EDITOR
            enemyProperty[i].EnemyNumber = i;

#endif
        }
    }



    public EnemyProperty GetEnemyByNumber(int enemyNumber, bool isElite = false)
    {
        foreach (EnemyProperty enemy in enemyProperty)
        {
            if (enemy.EnemyNumber == enemyNumber)
            {
                return enemy.GetEnemy(isElite);
            }
        }
        return null;
    }

    public EnemyProperty[] GetPackableGroup()
    {
        return enemyProperty == null
            ? new EnemyProperty[0]
            : enemyProperty.Where(e => e.isCatchable).ToArray();
    }

}
