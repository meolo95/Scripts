using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

//public enum CardElemental { None, Normal, Fire, Water, Earth, Wind, Lightning, All}
public enum CardType { skill, Strike, Magic}
public enum CardTarget { All, Enemy, Allies}
public enum Type { Attack, Spell, TargetSpell, None }
public enum CombatType { Ranged, Melee, None }

public enum PropertyType { Property, Debuff, Create, Basic}

[System.Serializable]
[CreateAssetMenu(fileName = "Property", menuName = "Scriptable Object/Property")]
public class Property : TarkovData
{
    public int tier = 1;
    public int cardNumber;
    public int enforce;
    public int maxEnforce = 1;
    public new string name;
    public Type type;
    public CardType cardType;
    public ElementType cardElemental;

    public PropertyType propertyType;

    [SerializeField] int cost;
    public Sprite sprite;
    public int money;

    public int unLock = 1;

    public bool isPackable = true;

    public bool isExtiction;
    public bool isTemporary;
    public int targetActive;

    public Sprite CardBackGround;
    public Sprite CardUIBackGround;
    public Sprite TierJem;

    public CardTarget CardTarget;

    public bool isCurse;



    public bool isRanged;
    public IfInRange range;
    public CardLimit[] Limit;

    public bool isAddLimitation;
    public LimitSet[] additionalLimitSet;

    public CardLimit ClickLimit;
    public CombatType combat;

    public bool DrawActive;
    public bool AbandonActive;
    public bool DevotionActive;
    


    public void SetCardBoard(Sprite CardBackGround, Sprite CardUIBackGround, Sprite TierJem)
    {
        this.CardBackGround = CardBackGround;
        this.CardUIBackGround = CardUIBackGround;
        this.TierJem = TierJem;
    }


    public Property GetProperty()
    {
        Property temp = new Property();
        temp = Instantiate(this);
        //temp = CloneProperty();
        temp.enforce = enforce;
        return temp;
    }
    public Property GetProperty(int enforce)
    {
        Property temp = new Property();
        temp = Instantiate(this);
        //temp = CloneProperty();
        temp.enforce = enforce;
        return temp;
    }


    public PairSet[] pairs;

    public int Volume { get { return volume - pairs[enforce].volumeMinus; } }


    public int Tier { get { return tier; } }
    public int CardNumber { get { return cardNumber; } set { cardNumber = value; } }
    public string Name { get { return $"{name}-{CardNumber.ToString("D3")}-Name-Enforce{enforce}"; } }
    public string PrivateDescription { get { return $"{name}-{CardNumber.ToString("D3")}-Description-Enforce{enforce}"; } }
    public Type Type { get { return type; } }

    public int Cost 
    {
        get
        {
            if (isInitiation)
            {
                return TempCost;
            }

            if (cost - pairs[enforce].costMinus < 0)
            {
                return 0;
            }
            return cost - pairs[enforce].costMinus;
        }
        set 
        { 
            cost = value;
            if (cost < 0)
            {
                cost = 0;
            }
            TempCost = Cost;
        }
    }

    int tempCost;

    public bool isInitiation;
    public void SetCostOnlyTurn(bool check)
    {
        if (check)
        {
            //TempCost = Cost;
        }
        isInitiation = check;
    }

    public int TempCost
    {
        get
        {
            return tempCost;
        }
        set
        {
            tempCost = value;
            if (tempCost < 0)
            {
                tempCost = 0;
            }
        }
    }



    public Sprite Sprite { get { return sprite; } }
    public bool IsExtiction { get { return isExtiction; } }

    public void Reinforce(int input)
    {
        if (enforce + input <= maxEnforce)
        {
            enforce += input;
        }
    }

    public void SetReinforce(int input)
    {
        if (input <= maxEnforce)
        {
            enforce = input;
        }
    }

    public Property CloneProperty()
    {
        return (Property)this.MemberwiseClone();
    }


    public int trueCost;

    public int IsCostChanged()
    {
        if (Cost < trueCost)
        {
            return 1;
        }
        else if (Cost > trueCost)
        {
            return -1;
        }
        else
        {
            return 0;
        }
    }
    


    public void OnValidate()
    {
        if (type == Type.Spell)
        {
            //targetActive = -1;
        }


        //foreach (var pair in pairs)
        //{
        //   pair.PrivateDescription = PrivateDescription;
        //}


#if UNITY_EDITOR
        // 변경된 오브젝트 표시

        trueCost = cost;
        EditorUtility.SetDirty(this);
#endif



    }


    public string GetDescription()
    {
        StringBuilder description = new StringBuilder();

        if (DrawActive)
        {
            description.AppendLine(LocalizationManager.GetLocalizedText("Keyword-000-Header"));
        }

        if (isInitiation)
        {
            description.AppendLine(LocalizationManager.GetLocalizedText("Keyword-093-Header"));
        }

        if (combat == CombatType.Melee)
        {
            description.AppendLine(LocalizationManager.GetLocalizedText("Keyword-001-Header"));
        }

        // 플레이스홀더는 치환하지 않고 그대로
        description.Append(LocalizationManager.GetLocalizedText(PrivateDescription));

        if (IsExtiction)
        {
            description.AppendLine();
            description.AppendLine(LocalizationManager.GetLocalizedText("Keyword-045-Header"));
        }

        Debug.Log(description.ToString());
        return description.ToString();
    }

}

[System.Serializable]
public class EnforceCal
{
    public Pair<int, int>[] CVMuliplier;

    public int Cost(int input)
    {
        if (CVMuliplier.Length > input)
        {
            return CVMuliplier[input].Key;
        }
        else
        {
            return 0;
        }
    }
    public int Volume(int input)
    {
        if (CVMuliplier.Length > input)
        {
            return CVMuliplier[input].Value;
        }
        else
        {
            return 0;
        }
    }
}


[System.Serializable]
public class PairSet 
{
    public Pair<AbActive, int>[] pairSet;

    public int costMinus;
    public int volumeMinus;



}

[System.Serializable]
public class LimitSet
{
    public IfInRange range;
    public CardLimit[] Limit;
}