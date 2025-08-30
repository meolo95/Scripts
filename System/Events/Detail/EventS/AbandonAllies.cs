using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "AbandonAllies", menuName = "Events/AbandonAllies")]
public class AbandonAllies : BasicEvent
{
    public bool isRandom;
    public bool isNonText;
    public EnemyProperty enemy;

    public override bool Activate()
    {
        PlayerManager.Instance.AbandonAllies(enemy);
        return true;
    }

    public override string Setup(int input)
    {
        if (isRandom)
        {
            var temper = PlayerManager.Instance.GetRandomAllies();
            if (temper != null)
            {
                enemy = temper.property;
            }
            else
            {
                enemy = null;
            }
        }

        if (enemy == null)
        {
            return "+" + "None!!" + "+";
        }

        return "+" + enemy.Name + "+";
    }

    public override EnemyProperty ReturnEnemy()
    {
        if (!isNonText)
        {
            return enemy;
        }
        return null;
    }

    public override bool If()
    {
        if (PlayerManager.Instance.fStructures.Count >= 1)
        {
            return true;
        }
        return false;
    }
}
