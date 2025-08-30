using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu (fileName = "LoadOut", menuName = "Scriptable Object/LoadOut")]
public class LoadOut : ScriptableObject
{
    public List<Property> CardList;
    public List<Relics> RelicList;
    public List<BasicItem> ItemList;
    public List<EnemyProperty> EnemyList;

    public int cap;
    public int maxCap;

    public int addCapacity;

    public int stashCap;

    public bool isStash;
    public void SetType(bool isStash)
    {
        this.isStash = isStash;
    }

    public float difficultyCap
    {
        get
        {
            if (StageManager.Instance == null)
                return 1;


            float calculated = (StageManager.Instance.Difficulty) * 0.25f + 1f;

            return calculated;
        }
    }

    public int GetDifficultyBonus(int difficulty)
    {
        return (int)((difficulty * 0.25f + 0.75) * 100f);
    }

    public int moneyCap
    {
        get
        {
            if (StageManager.Instance == null || StageManager.Instance.Moneys == null)
                return 0;

            int calculated = StageManager.Instance.Moneys.Money / 10;
            return Mathf.Min(calculated, 50); // 최대 +50 제한
        }
    }

    public int floorCap
    {
        get
        {
            int calculated = (StageManager.Instance.floorSystem.FloorNumber + 1) * 5;
            return calculated;
        }
    }

    public int TMaxCap
    {
        get
        {
            if (isStash)
            {
                return stashCap + floorCap;
            }

            return (int)((maxCap + addCapacity + moneyCap) * difficultyCap); // 여기서 moneyCap 프로퍼티 재사용
        }
    }


    public void LOReset()
    {
        SetType(false);
        maxCap = 25;
        addCapacity = 0;
        cap = 0;
        stashCap = 25;

        if (CardList != null)
        {
            CardList.Clear();
        }
        if (RelicList != null)
        {
            RelicList.Clear();
        }
        if (ItemList != null)
        {
            ItemList.Clear();
        }
        if (EnemyList != null)
        {
            EnemyList.Clear();
        }
    }

    public void SetText(TextMeshProUGUI current, TextMeshProUGUI max, bool isTarkove = false)
    {
        current.text = cap.ToString();

        if (isStash)
        {
            int total = TMaxCap;
            int extra = floorCap;
            max.text = $"{total}\n<color=#00FF00>(+{extra})</color>";
            return;
        }

        if (isTarkove)
        {
            int total = TMaxCap;
            int extra = moneyCap;
            int difficultyExtra = (int)(difficultyCap * 100);
            max.text = $"{total}\n<color=#FFFF00>(+{extra})</color> <color=#FFA500>({difficultyExtra}%)</color>";  // HTML 노란색
            return;
        }
        max.text = (TMaxCap).ToString();
    }


    public bool CardIn(Property property)
    {
        if (CardList.Contains(property))
        {
            CardOut(property);
            return false;
        }
        else
        {
            if (cap + property.Volume <= TMaxCap)
            {
                cap += property.Volume;
                CardList.Add(property);
                AudioManager.Instance.Play("LOGet");
                return true;
            }
            else
            {
                AudioManager.Instance.Play("LOBlock");
                return false;
            }
        }
        

    }


    public bool RelicIn(Relics relics)
    {
        if (RelicList.Contains(relics))
        {

            if (isStash)
            {
                RelicOut(relics);
                return false;
            }

            if (TMaxCap - relics.GetAddVolume < cap)
            {
                return true;
            }
            RelicOut(relics);
            return false;
        }
        else
        {
            if (!LoadOutManager.Instance.enterM.InGame)
            {
                foreach (var relic in RelicList)
                {
                    if (relic.relicNumber == relics.relicNumber)
                    {
                        AudioManager.Instance.Play("LOBlock");
                        return false;
                    }
                }
            }

            if (cap + relics.volume <= TMaxCap)
            {
                cap += relics.volume;
                RelicList.Add(relics);
                addCapacity += relics.GetAddVolume;
                AudioManager.Instance.Play("LOGet");
                return true;
            }
            else
            {
                AudioManager.Instance.Play("LOBlock");
                return false;
            }
        }
    }


    public void ItemIn(BasicItem item)
    {
        ItemList.Add(item);
    }
    public bool EnemyIn(EnemyProperty enemy)
    {
        if (EnemyList.Contains(enemy))
        {
            EnemyOut(enemy);
            return false;
        }
        else
        {
            if (cap + enemy.volume <= TMaxCap)
            {
                cap += enemy.volume;
                EnemyList.Add(enemy);
                AudioManager.Instance.Play("LOGet");
                return true;
            }
            else
            {
                AudioManager.Instance.Play("LOBlock");
                return false;
            }
        }

    }

    public void CardOut(Property property)
    {
        cap -= property.Volume;
        CardList.Remove(property);
        AudioManager.Instance.Play("LOLose");

    }
    public bool RelicOut(Relics relic)
    {
        int adder = relic.GetAddVolume;

        if (isStash)
        {
            adder = 0;
        }

        if (TMaxCap - adder < cap)
        {
            return false;
        }
        else
        {
            cap -= relic.volume;
            addCapacity -= adder;

            RelicList.Remove(relic);
            AudioManager.Instance.Play("LOLose");

            return true;
        }

    }
    public void ItemOut(BasicItem item)
    {
        
        ItemList.Remove(item);
    }
    public void EnemyOut(EnemyProperty enemy)
    {
        cap -= enemy.volume;
        EnemyList.Remove(enemy);
        AudioManager.Instance.Play("LOLose");
    }

    
}
