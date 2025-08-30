using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System;
using DG.Tweening;
using UnityEngine.UI;

public enum EnemyType { Basic, Elite, Boss }
public class EnemyStructure : Structure
{


    public EnemyBehavior Behavior;


    //public SpriteRenderer icon;
    //public SpriteRenderer elementalIcon;

    public Image icon;

    public EnemyType enemyType;
    
    //public Image elementalIcon;


    public RelicPieceManager relicPieceInven;

    public void Equip(Relics relic)
    {
        relicPieceInven.Equip(relic);
    }

    public void UnEquip()
    {
        relicPieceInven.UnEquip();
    }

    public bool IsEquipped()
    {
        return relicPieceInven.IsEquipped();
    }

    public bool IsEquipped(Relics relic)
    {
        return relicPieceInven.equippedRelic == relic;
    }

    public override bool IsEquipped(int relicNumber)
    {
        if (relicPieceInven.IsEquipped())
        {
            return relicPieceInven.equippedRelic.relicNumber == relicNumber;
        }
        return false;
    }

    int dealAmount;

    public int DealAmount
    {
        get
        {
            if (enemyType == EnemyType.Elite)
            {
                return (int)(dealAmount * 2f);
            }
            return dealAmount;
        }
        set
        {
            dealAmount = value;
        }
    }

    public float rate;
    float rateCoefficient;

    public EnemyProperty property;

    public string sound;

    public TextMeshPro Tag;
    public TextMeshPro sequence;

    public SpriteList behaviorIcon;

    public GameObject possibleOutline;

    public CommandIcon commandIcon;

    //public bool isElite;

    public void SetElite(bool check, bool isBoss = false)
    {
        if (isBoss)
        {
            enemyType = EnemyType.Boss;
            return;
        }

        if (check)
        {
            enemyType = EnemyType.Elite;
        }
        else
        {
            enemyType = EnemyType.Basic;
        }
    }

    public override void awakeSet()
    {
        base.awakeSet();
        UIs.AwakeSetup(this);
        BuffManager.SetUp(this);
        //GlobalEventManager.Instance.EnemyTurnStart += ResetDefense;
        HpReduce += DieCheck;
        isEnemy = true;
        structureType = StructureType.Enemy;
        commandIcon.Setup();
    }

    public virtual void SetUp(EnemyProperty ep)
    {
        PortraitSetup(ep.portrait, true);

        if (ep.isUsingAnimation)
        {
            spineMaker.Setup(ep.spineObject.spineParts);
        }
        else
        {
            spineMaker.SetOff();
        }


        property = ep.GetEnemy();
        this.name = ep.Name;
        Tag.text = name.ToString();
        Tag.gameObject.SetActive(false);

        if (ep.isBoss)
        {
            float tempHp = ep.HP;
            switch (StageManager.Instance.Difficulty)
            {
                case 0:
                    tempHp *= 1f;
                    break;
                case 1:
                    tempHp *= 1.4f;
                    break;
                case 2:
                    tempHp *= 1.8f;
                    break;
                case 3:
                    tempHp *= 2.2f;
                    break;
                case 4:
                    tempHp *= 2.6f;
                    break;
                case 5:
                    tempHp *= 3.0f;
                    break;


            }
            MaxHp = (int)tempHp;
        }
        else
        {
            MaxHp = ep.HP;
        }

        h = MaxHp;


        shield = 0;
        DealAmount = ep.DealAmount;

        if (ep.IsElite)
        {
            rate = 1;
        }
        else
        {
            rate = ep.Rate;
        }

        if (rate != 0)
        {
            rateCoefficient = ep.Rate;
        }
        else
        {
            rateCoefficient = 0f;
        }

        sound = ep.sound;
        elementType = ep.ElementType;
        element = new Element(elementType);
        elementForce = new ElementForce();
        ProtectionValue = ep.ProtectionValue;
        PublicSetUp();
        FirstBuffs = ep.FirstBuffs;
        EliteBuffs = ep.EliteBuffs;
        SetElemental(ep.ElementType);
        SetElite(ep.IsElite, ep.isBoss);



        relicPieceInven.Setup(this);
    }

    private void Update()
    {
        SetTMIcons();
    }


    protected void LeaveBattle()
    {
        //sprite.DOFade(0f, 1f).OnKill(() => gameObject.SetActive(false));
        rendering.Distortion();
    }

    protected void LeaveNego(bool check)
    {
        if (check)
        {

            rendering.CatchDistortion();
        }
        else
        {

            rendering.FailDistortion();
        }
    }

    public void PlaySound()
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => AudioManager.Instance.Play(sound));
    }

    public override void FieldIn()
    {
        Behavior = Instantiate(property.Behavior);
        Behavior.SetUp(this, PlayerManager.Instance.FriendlyStructures, EnemyManager.Instance.enemyStructures,
            PlayerManager.Instance.row, EnemyManager.Instance.row);
        Behavior.FieldIn();


        //BuffManager.BattleEndBuffsNow();
        FirstUISetUp();

        if (enemyType == EnemyType.Elite)
        {
            BuffManager.BattleEndBuffs();

            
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


            BuffManager.AwakeBuff(FirstBuffs);

            Frame.sprite = BasicFrame;
        }


        relicPieceInven.RelicOn();

    }
    

    public override void FieldOut()
    {
        UnEquip();
        BattleEndStructure();
        if (Behavior != null)
        {
            Behavior.FieldOut();
        }
        Behavior = null;

        relicPieceInven.RelicOff();
    }




    void DieNow()
    {
        SetMaxHp(0);
        state = State.Die;
        FieldOut();
        EnemyManager.Instance.EnemyDie(this);
    }

    public override void DieCheck(Structure killer)
    {


        if (Hp <= 0)
        {
            //CardManager.Instance.target = null;

            if (killer != null)
            {
                if (killer.state == State.Live)
                {
                    killer.KillEvent(this);
                }
            }

            if (state == State.Die)
            {
                return;
            }

            DieEvent(killer);

            DieNow();
            ActionQueueManager.Instance.EnqueueVoidAction(LeaveBattle);


            EnemyManager.Instance.IfBattleEnd();
        }
    }

    public bool NegoSuceed()
    {
        if (Utils.Random(Percentage()))
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => LeaveNego(true), 3f);
            DieNow();
            EnemyManager.Instance.IfBattleEnd();
            return true;
        }
        else
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => LeaveNego(false), 3f);
            return false;
        }
    }

    public float Percentage()
    {
        float percentHp = (float)Hp / MaxHp;

        // 기본은 5%
        float threshold = 0.15f;

        if (enemyType == EnemyType.Elite)
        {
            threshold = 0.1f;
        }


        // 단, 작은 체력은 2HP 이하에서는 무조건 보장되도록 완화
        float minByHp = 2f / MaxHp; // 체력 2가 차지하는 비율
        if (minByHp > threshold)
            threshold = minByHp;

        if (percentHp <= threshold)
            return rate;

        float adjustedPercent = (percentHp - threshold) / (1f - threshold);
        return (1f - adjustedPercent) * rate;
    }


    public void CatchPredicUISetUp(bool isFree = false)
    {
        if (isFree)
        {
            UIs.MoneyPredict(0, (int)(Percentage() * 100));
        }
        else
        {
            UIs.MoneyPredict(DealAmount, (int)(Percentage() * 100));
        }
    }
    public void CatchPredicUIBack()
    {
        UIs.MoneyPredictBack();
    }

    public void StructureOutLine(bool check)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => rendering.OutLine(check));
        //ActionQueueManager.Instance.EnqueueVoidAction(() => cell.SelectCell(check));
    }

    

    public void TagSet(bool check)
    {
        Tag.gameObject.SetActive(check);
        if (this is FriendlyStructure fStructure)
        {
            //commandIcon.SetCursor(check);
        }
    }

    



    public Sprite GetBehaviorIcon()
    {
        if (Behavior == null)
        {
            return behaviorIcon.sprites[(8)];
        }

        if (BuffManager.BuffNumber(Buff.Sleep) != 0)
        {
            return behaviorIcon.sprites[(8)];
        }

        EnemyState state = Behavior.state;

        return behaviorIcon.sprites[((int)state)];

        switch (state)
        {
            case EnemyState.Attack:
                return behaviorIcon.sprites[0];
            case EnemyState.Shield:
                return behaviorIcon.sprites[1];
            case EnemyState.Curse:
                return behaviorIcon.sprites[2];
            case EnemyState.Bless:
                return behaviorIcon.sprites[3];
            case EnemyState.AttackHybrid:
                return behaviorIcon.sprites[4];
            case EnemyState.ShieldHybrid:
                return behaviorIcon.sprites[5];
            case EnemyState.Melee:
                return behaviorIcon.sprites[6];

        }

        return null;
    }

    public void SetBehaviorIcon()
    {
       icon.sprite = GetBehaviorIcon();
    }

    public void SetSequence(int input)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => sequence.text = input.ToString());
    }

    public void SetTMIcons()
    {
        if (TurnManager.Instance.turn != ETurn.Myturn)
        {
            commandIcon.IsMyTurn(false);
            
            commandIcon.SetMove(false);
            commandIcon.IsTargeting(false);
            commandIcon.SetTarget(false);
            return;
        }
        else
        {
            commandIcon.IsMyTurn(true);
        }

        if (Behavior == null)
        {
            commandIcon.SetMove(false);
            commandIcon.IsTargeting(false);
            commandIcon.SetTarget(false);
            return;
        }

        if (Behavior.CurrentActives == null)
        {
            commandIcon.SetMove(false);
            commandIcon.IsTargeting(false);
            commandIcon.SetTarget(false);
            return;
        }

        commandIcon.SetMove(Behavior.IsWillMove());

        


        if (Behavior.CurrentActives.type == Type.Attack)
        {
            commandIcon.IsTargeting(true);
        }
        else
        {
            commandIcon.IsTargeting(false);
        }

        if (Behavior.CurrentTarget == null)
        {
            commandIcon.SetTarget(false);
        }
        else
        {
            commandIcon.SetTarget(true);
        }
    }

    public override void PlayAnimation(string parameter, bool value)
    {
        if (property.isUsingAnimation && spineMaker != null)
        {
            spineMaker.SetParameter(value, parameter);
        }
    }

}



