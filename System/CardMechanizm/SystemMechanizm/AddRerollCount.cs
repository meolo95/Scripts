using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MerchantActive { rerollLimit, rerollMoney, addRerollCount, basicLevelMoney, tempLevelMoney, tempDeletePrice }

[System.Serializable]
[CreateAssetMenu(fileName = "AddRerollCount", menuName = "AbActive/System/AddRerollCount")]
public class AddRerollCount : AbActive
{

    public MerchantActive merchantActive;

    public override void Activate(int num)
    {
        int limit = -1;
        int money = -1;
        int count = -1;
        int basicLevelMoney = -1;
        int tempLevelMoney = -1;
        int tempDeletePrice = -1;

        switch (merchantActive)
        {
            case MerchantActive.rerollLimit:
                limit = num;
                break;
            case MerchantActive.rerollMoney:
                money = num;
                break;
            case MerchantActive.addRerollCount:
                count = num;
                break;
            case MerchantActive.basicLevelMoney:
                basicLevelMoney = num;
                break;

            case MerchantActive.tempLevelMoney:
                tempLevelMoney = num;
                break;

            case MerchantActive.tempDeletePrice:
                tempDeletePrice = num;
                break;
        }

        StageManager.Instance.selector.SetMerchantCalculation(limit, money, count, basicLevelMoney, tempLevelMoney, tempDeletePrice);
    }

}