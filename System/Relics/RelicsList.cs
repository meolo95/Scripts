using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "RelicList", menuName = "Relics/RelicList")]
public class RelicsList : ScriptableObject
{
    public Relics[] relics;

    public CardSprites cardSprites;

    public Relics GetRelicById(int id)
    {
        foreach (Relics relic in relics)
        {
            if (relic.relicNumber == id)
                return relic;
        }
        return null;
    }

    public void OnValidate()
    {
        for (int i = 0; i < relics.Length; i++)
        {
            relics[i].relicNumber = i;
            relics[i].tierGem = SetJemSprite(relics[i].Tier);

#if UNITY_EDITOR
            // 변경된 오브젝트 표시
            EditorUtility.SetDirty(relics[i]);
#endif

        }
    }

    public Sprite SetJemSprite(int tier)
    {
        return cardSprites.tiers[tier];
    }


    public Relics RandomRelics()
    {
        Relics temp = relics[Utils.GetRandomIndex(0, relics.Length)];
        return temp;
    }

}
