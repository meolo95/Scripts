using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TarcovSelector
{
    public CardData cardData;
    public RelicData relicData;
    public ItemData itemData;
    public EnemyData enemyData;
    
    public void SaveCard(List<Property> cards)
    {
        cardData.pairs = new Pair<int, int>[cards.Count];
        
        for (int i = 0; i < cards.Count; i++)
        {
            cardData.pairs[i] = new Pair<int, int>(cards[i].cardNumber, cards[i].enforce);
        }

        DataManager.Instance.SaveCardData(cardData);
    }

    public void SaveRelic(List<Relics> relics)
    {
        relicData.relics = new int[relics.Count];

        for (int i = 0;i < relics.Count;i++)
        {
            relicData.relics[i] = relics[i].relicNumber;
        }

        DataManager.Instance.SaveRelicData(relicData);
    }

    public void SaveItem(List<BasicItem> items)
    {
        itemData.items = new int[items.Count];

        for (int i =0;i<items.Count;i++)
        {
            itemData.items[i] = items[i].itemNumber;
        }

        DataManager.Instance.SaveItemData(itemData);
    }
    public void SaveEnemy(List<EnemyProperty> enemies)
    {
        enemyData.enemies = new EnemyEntry[enemies.Count];

        for (int i = 0; i < enemies.Count; i++)
        {
            enemyData.enemies[i] = new EnemyEntry
            {
                enemyId = enemies[i].EnemyNumber,
                isElite = enemies[i].IsElite
            };
        }

        DataManager.Instance.SaveEnemyData(enemyData);
    }
}
