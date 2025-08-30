using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlliesPanel : MonoBehaviour, IClickHandler
{
    public Show enemySlots;

    public Stack<EnemyInfo> UsingInfo = new Stack<EnemyInfo>();

    public EnemyInfo[] enemies;
    
    public void Setup()
    {
        enemies = enemySlots.GetComponents<EnemyInfo>();
        foreach (var enemy in enemies)
        {
            enemy.HandlerSetup(this);
        }
    }

    public void Get(FriendlyStructure fStructure)
    {
        SurplusUI().SetUp(fStructure.property);
    }

    public void Lose(FriendlyStructure fStructure)
    {
        Debug.Log(fStructure.property.Name);
        GetUI(fStructure.property).SetOffOnly();

    }


    public bool HandleClick(EnemyProperty enemy)
    {
        if (enemy == null)
        {
            return false;
        }
        return RelicsManager.Instance.SetCaster(enemy);
    }


    public EnemyInfo SurplusUI()
    {
        foreach (var enemy in enemies)
        {
            if (!enemy.isUsing)
            {
                enemy.isUsing = true;
                return enemy;
            }
        }

        return null;
    }

    public EnemyInfo GetUI(EnemyProperty property)
    {
        foreach ( var enemy in enemies)
        {
            if (enemy.enemy == property)
            {
                Debug.Log(property.Name);
                return enemy;
            }
        }

        return null;
    }
}
