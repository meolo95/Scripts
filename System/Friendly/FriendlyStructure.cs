using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class FriendlyStructure : EnemyStructure
{
    public int upkeep;

    public bool isInstructed;

    private void Update()
    {
        SetTMIcons();
        SetInstructMark();
    }

    public override void awakeSet()
    {
        UIs.AwakeSetup(this);
        BuffManager.SetUp(this);

        //GlobalEventManager.Instance.MyTurnStart += ResetDefense;
        HpReduce += DieCheck;
        structureType = StructureType.Allies;
        //GlobalEventManager.Instance.MyTurnStart += EventMethod;
    }

    public override void SetUp(EnemyProperty ep)
    {

        PortraitSetup(ep.portrait, false);


        property = ep.GetEnemy();
        this.name = ep.Name;
        Tag.text = name.ToString();
        Tag.gameObject.SetActive(false);
        MaxHp = ep.HP;
        h = MaxHp;
        shield = 0;
        DealAmount = ep.DealAmount;
        sound = ep.sound;
        elementType = ep.ElementType;
        element = new Element(elementType);
        elementForce = new ElementForce();
        ProtectionValue = ep.ProtectionValue;
        PublicSetUp();
        FirstBuffs = ep.FirstBuffs;
        EliteBuffs = ep.EliteBuffs;
        SetElemental(ep.ElementType);
        SetElite(property.IsElite, ep.isBoss);

        relicPieceInven.Setup(this);
    }


    public override void FieldIn()
    {
        Behavior = Instantiate(property.Behavior);
        Behavior.SetUp(this, EnemyManager.Instance.enemyStructures, PlayerManager.Instance.FriendlyStructures,
            EnemyManager.Instance.row, PlayerManager.Instance.row);
        Behavior.FieldIn();


        FirstUISetUp();

        //SetElite(IsElite);

        if (enemyType == EnemyType.Elite)
        {
            BuffManager.BattleEndBuffs();

            if (StageManager.Instance.IsAlliesSleep(property.tier) != 0)
            {
                BuffManager.GiveBuff(Buff.Sleep, StageManager.Instance.IsAlliesSleep(property.tier));
            }
            BuffManager.AwakeBuff(EliteBuffs);

            Frame.sprite = EliteFrame;
        }
        else if (enemyType == EnemyType.Boss)
        {
            BuffManager.BattleEndBuffs();


            BuffManager.AwakeBuff(EliteBuffs);

            Frame.sprite = BossFrame;
        }
        else
        {
            BuffManager.BattleEndBuffs();

            if (StageManager.Instance.IsAlliesSleep(property.tier) != 0)
            {
                BuffManager.GiveBuff(Buff.Sleep, StageManager.Instance.IsAlliesSleep(property.tier));
            }
            BuffManager.AwakeBuff(FirstBuffs);

            Frame.sprite = BasicFrame;
        }
    }

    public override void FieldOut()
    {
        BattleEndStructure();


        if (Behavior != null)
        {
            Behavior.FieldOut();
            Behavior = null;
        }
        else
        {
            Debug.LogWarning("FieldOut 호출 시 Behavior가 이미 null입니다.");
        }
    }

    public override void DieCheck(Structure killer)
    {
       

        if (Hp <= 0)
        {
            if (state == State.Die)
            {
                return;
            }


            if (killer != null)
            {
                if (killer.state == State.Live)
                {
                    killer.KillEvent(this);
                }
            }


            //GlobalEventManager.Instance.BattleEnd -= BattleEndStructure;

            DieEvent(killer);

            

            DieNow();
            ActionQueueManager.Instance.EnqueueVoidAction(LeaveBattle);



            EnemyManager.Instance.IfBattleEnd();
        }
    }

    public void DieNow()
    {
        SetMaxHp(0);
        state = State.Die;
        FieldOut();
        PlayerManager.Instance.AlliesOut(this);
    }

    public void InstructTooltip()
    {
        if (!isInstructed)
        {
            UIs.InstructTooltip();
        }
    }

    public void SetInstruct(bool check)
    {
        isInstructed = check;
    }

    public void SetInstructMark()
    {
        if (TurnManager.Instance.turn == ETurn.Myturn)
        {
            commandIcon.SetInstructMark(isInstructed);
        }
        else
        {
            commandIcon.InstructOff();
        }

    }

}
