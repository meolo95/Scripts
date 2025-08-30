using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "EnemyInterpret", menuName = "Events/EnemyInterpret")]
public class EnemyInterpret : BasicEvent
{
    public override bool Activate(int input)
    {

        RelicsManager.Instance.EquiperOpen();

        return true;
    }

    public override bool If()
    {
        if (PlayerManager.Instance.fStructures.Count == 0)
        {
            return false;
        }

        if (!RelicsManager.Instance.relicInven.holdingRelics.Any(r => r.isImprintable))
        {
            return false;
        }

        return true;
    }
}
