using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class PlayerStructure : Structure
{
    int maxmana;
    int mana;

    public override bool IsEquipped(int relicNumber)
    {
        return RelicsManager.Instance.IsEquiped(relicNumber);
    }

    public override int MaxHp
    {
        get
        {
            return maxHp;
        }
        set
        {
            maxHp = value;

            if (maxHp <= 0)
            {
                maxHp = 1;
            }

            if (BuffManager.BuffNumber(Buff.Mutation) == 0)
            {
                if (Hp > maxHp)
                {
                    //Debug.Log("HpOver" + Hp + ", " + maxHp + "NoMutation");
                    Hp = maxHp;
                }
            }
            else
            {
                //Debug.Log(Hp + ", " + maxHp + "Mutation");
            }


            UISetUp();

            PlayerManager.Instance.MaxHp.Set(maxHp);
            PlayerManager.Instance.HpUISet(h, maxHp);
        }
    }

    public override int Hp
    {
        get
        {
            return h;
        }
        set
        {
            h = value;
            if (h < 0)
            {
                h = 0;
            }
            UISetUp();
            ActionQueueManager.Instance.EnqueueVoidActionBoth(() => PlayerManager.Instance.Hp.Set(h));
            PlayerManager.Instance.HpUISet(h, maxHp);
        }
    }

    public int Mana 
    {
        get 
        {
            return mana;
        }
        set
        {
            mana = value;
            ActionQueueManager.Instance.EnqueueVoidAction(() => PlayerManager.Instance.SetManaText(mana));
        }
    }

    public override void awakeSet()
    {
        base.awakeSet();
        UIs.AwakeSetup(this);
        //GlobalEventManager.Instance.BattleEnd += BattleEndStructure;
        BuffManager.SetUp(this);
        HpReduce += DieCheck;
        structureType = StructureType.Player;

    }

    public void SetUp(PlayerNums pNums)
    {

        PortraitSetup(pNums.portrait, false);

        this.name = pNums.Name;
        MaxHp = pNums.HP;
        this.maxmana = pNums.MaxMana;
        this.ProtectionValue = pNums.ProtectionValue;
        Hp = MaxHp;
        shield = 0;
        Mana = maxmana;
        elementType = ElementType.Normal;
        element = new Element(elementType);
        elementForce = new ElementForce();
        SetElemental(elementType);
        isHealPossible = true;

        //GlobalEventManager.Instance.MyTurnStart += ManaUpdate;
        //GlobalEventManager.Instance.MyTurnStart += ResetDefense;
       
        PublicSetUp();
        ManaUpdate();
    }

    public override void BattleEndStructure()
    {
        base.BattleEndStructure();
        //ManaUpdate();
        ManaZero();
        
    }

    public override void FieldIn()
    {
        FirstUISetUp();
        BuffManager.BattleEndBuffsNow();

        IngameUIManager.Instance.ReadyOne();

        TutorialManager.Instance.ExecuteFlag("TutorialSetPlayer");
    }
    public override void FieldOut()
    {
        BattleEndStructure();

        if (TurnManager.Instance.turn == ETurn.ReadyTurn)
        {
            IngameUIManager.Instance.ReadyZero();
            TutorialManager.Instance.ExecuteFlag("TutorialSetPlayer");
        }
    }

    public override void BeforeTurnStart()
    {
        base.BeforeTurnStart();
        ManaUpdate();
        //ManaZero();
    }

    void DieNow()
    {
        SetMaxHp(0);
        state = State.Die;
        FieldOut();
        TurnManager.Instance.turn = ETurn.ChooseTurn;
    }

    protected void LeaveBattle()
    {
        rendering.Distortion();
    }

    public override void DieCheck(Structure killer)
    {
        if (Hp <= 0)
        {
            //CardManager.Instance.target = null;


            DieNow();
            ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.BgmPause());
            ActionQueueManager.Instance.EnqueueVoidActionAfter(LeaveBattle, 3f);

            ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.SceneBackground("DefeatTheme"));
            ActionQueueManager.Instance.EnqueueVoidAction(() => LoadOutManager.Instance.enterM.DefeatPanelOn());
            ActionQueueManager.Instance.EnqueueVoidAction(() => ActionQueueManager.Instance.Queueing(false));

        }
    }


    public void ManaSet(int num)
    {
        Mana += num;
        if (Mana < 0)
        {
            Mana = 0;
        }
    }


    public void ManaUpdate()
    {
        Mana += maxmana;
    }

    public void ManaZero()
    {
        Mana = 0;
    }

    

    public void HpManu(int input)
    {
        Hp += input;
    }

    

}
