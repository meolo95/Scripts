using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class TaxSystem
{
    [SerializeField] TextMeshProUGUI HadesText;
    [SerializeField] TextMeshProUGUI Tax;
    public TaxTable taxTable;
    MoneyManu Moneys;
    FloorSystem FloorSystem;
    int hadesCount = 0;

    public void SetUp(FloorSystem floorSystem, MoneyManu Moneys)
    {
        HadesText.text = hadesCount.ToString();
        //GlobalEventManager.Instance.BattleEnd += TaxCount;
        //Tax.text = taxTable.taxes[floorNumber].ToString();
        this.Moneys = Moneys;
        FloorSystem = floorSystem;
    }

    public void SetFloorNumber()
    {
        Tax.text = taxTable.taxes[FloorSystem.FloorNumber].ToString();
    }

    public int HadesCount
    {
        get
        {
            return hadesCount;
        }
        private set
        {
            hadesCount = value;
            HadesText.text = hadesCount.ToString();
        }
    }
    public void TaxCount()
    {
        HadesCount++;
        if (HadesCount == 5)
        {
            Moneys.MoneySet(-taxTable.taxes[FloorSystem.FloorNumber]);
            HadesCount = 0;
        }
    }
}
