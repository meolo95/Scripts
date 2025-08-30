using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public enum Position { none, front, back }


[System.Serializable]
[CreateAssetMenu(fileName = "EnemyProperty", menuName = "Scriptable Object/EnemyProperty")]
public class EnemyProperty : StructureProperty
{
    [SerializeField] new string name;
    [SerializeField] int hp;
    [SerializeField] int eliteHp;
    [SerializeField] int dealAmount;
    [SerializeField] float rate;
    [SerializeField] ElementType elementtype;
    [SerializeField] EnemyBehavior behavior;
    [SerializeField] int protectionValue;
    [SerializeField] public bool isCatchable = true;
    public bool isTutorial = false;

    public EnemyCondition condition;

    public int tier;
    public int Value;
    public Position position;

    public bool isBoss;

    bool isElite;
    public bool IsElite
    {
        get
        {
            return isElite;
        }
        set
        {
            isElite = value;
        }
    }


    [TextArea(3, 10)]
    public string description;

    public string sound;

    public Pair<Buff, int>[] FirstBuffs;
    public Pair<Buff, int>[] EliteBuffs;

    public int EnemyNumber;

    public string Name { get { return LocalizationManager.GetLocalizedText(name); } set { name = value; } }
    public int HP 
    { 
        get 
        { 
            if (isElite)
            {
                return eliteHp;
            }
            return hp;
        }
    }
    public int DealAmount { get { return dealAmount; } }
    public float Rate 
    { 
        get
        { 
            return rate; 
        }
    }
    public ElementType ElementType { get { return elementtype; } }
    public EnemyBehavior Behavior { get { return behavior; } }
    public int ProtectionValue { get {  return protectionValue; } }

    public void OnValidate()
    {
        //EliteBuffs = FirstBuffs;
        //EditorUtility.SetDirty(this);
    }

    public EnemyProperty GetEnemy(bool isElite)
    {
        EnemyProperty temp = new EnemyProperty();
        temp = Instantiate(this);
        temp.IsElite = isElite;
        return temp;
    }

    public EnemyProperty GetEnemy()
    {
        EnemyProperty temp = new EnemyProperty();
        temp = Instantiate(this);
        temp.IsElite = isElite;
        return temp;
    }
}


[System.Serializable]
public class EnemyCondition
{
    public int minimumFieldNumber = 0;
}