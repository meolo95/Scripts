using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class EnemyInHp : EnemyInfo
{
    public HpBar bar;

    //public UIRendering render;

    public void AddSetup(Structure structure)
    {
        bar.OnHpChanged(structure.Hp, structure.MaxHp);
    }


}
