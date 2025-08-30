using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;
using Unity.VisualScripting;
using Unity.Mathematics;
using Unity.Burst.CompilerServices;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum Line { Front, Back}

public enum State { Live, Die}

public enum StructureType { Player, Allies, Enemy}

public class Structure : MonoBehaviour
{
    public new string name;
    protected int maxHp;

    public StructureType structureType;


    public virtual int MaxHp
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
                    Debug.Log("HpOver" + Hp + ", " + maxHp + "NoMutation");
                    Hp = maxHp;
                }
                else
                {
                    Debug.Log("HpNotOver" + Hp + ", " + maxHp + "NoMutation");
                }
            }
            else
            {
                Debug.Log(Hp + ", " + maxHp + "Mutation");
            }


            UISetUp();
        }
    }
    protected int h; // 이게 0이되었을때 Estate가 die가 된다. setactive false를 제외한 모든 로직이 동작한다.
    // EnemyDie이벤트도 여기서 일어난다. (단, 이벤트에서도 당연히 큐에 올리는 형식일것)
    //당연히, 모든 line에서도, list에서도 제외된다.
    protected int shield = 0;

    public State state;

    public UIStructure UIs;

    public bool isEnemy;

    public event Action SetBuff;

    public ElementType elementType;
    ElementType tempElementType;

    public ElementForce elementForce;
    public Element element;

    bool isTempElement;
    public ElementType GetElementType
    {
        get
        {
            if (isTempElement)
            {
                return tempElementType;
            }
            return elementType;
        }
    }
    public void SetElement(ElementType elementType, bool isTemp)
    {
        if (isTemp)
        {
            isTempElement = isTemp;
            tempElementType = elementType;
            element = new Element(tempElementType);
            SetElemental(tempElementType);
        }
    }

    public bool isAllies;

    public Line line;

    public LineCell cell;

    public PortraitMaker portraitMaker;
    public SpinePortrait spineMaker;

    public StructureRendering rendering;

    public event Action<Structure> Hit;
    public event Action <Structure>HpReduce;
    public event Action<LineCell, LineCell> Move;
    public event Action<Structure> Kill;
    public event Action Melee;
    public event Action<Structure> Die;
    public event Action<Structure> MeleeHit;
    public event Action<Structure> AttackStructure;


    public Pair<Buff, int>[] FirstBuffs;
    public Pair<Buff, int>[] EliteBuffs;

    public int ProtectionValue;

    public Sprite BasicFrame;
    public Sprite EliteFrame;
    public Sprite BossFrame;
    public SpriteRenderer Frame;
    public Image elementalIcon;

    


    #region Calculation
    public int LineCal(Line casterLine, int input)
    {

        if (casterLine == Line.Front)
        {
            return input;
        }
        else
        {
            return (int)(Utils.GetEpsilonValue(input * 1.3f));
        }

        if (line == Line.Front)
        {
            if (casterLine == Line.Front)
            {
                return input;
            }
            else
            {
                return (int)(Utils.GetEpsilonValue(input * 0.9f));
            }
        }
        else
        {
            if (casterLine == Line.Front)
            {
                return (int)(Utils.GetEpsilonValue(input * 0.9f));
            }
            else
            {

                return (int)(Utils.GetEpsilonValue(input * 0.7f));
            }

        }
    }

    public int LineMeleeCal(Line casterLine, int input)
    {
        if (casterLine == Line.Front)
        {
            return (int)(Utils.GetEpsilonValue(input * 1.3f));
        }
        else
        {
            return input;
        }
    }

    public virtual int ElementHit(ElementType e, int input)
    {
        if (BuffManager.BuffNumber(Buff.Resistance) != 0)
        {
            return element.ResistanceCal(e, input);
        }

        //return input;

        return element.AdditionalCal(e, (int)elementForce.Hit(e, input));
    }


    // 원거리 공격 피격자 계산
    public virtual int AddCalculation(int input, ElementType elementType, Line casterLine)
    {
        int temp = AddCalculation(input, elementType);
        //int temp = input;

        if (BuffManager.BuffNumber(Buff.Stigma) != 0)
        {
            temp = temp * 150 / 100;
        }

        if (BuffManager.BuffNumber(Buff.Protection) != 0)
        {
            temp = (int)(Utils.GetEpsilonValue(temp * 0.75f));
        }

        if (RelicsManager.Instance.IsEquiped(151))
        {
            if (isEnemy)
            {
                temp = BuffManager.BuffActNum(Buff.Fatigue, temp);
            }
        }

        if (BuffManager.BuffNumber(Buff.Blur) != 0)
        {
            return 1;
        }

        return Mathf.Max(1,temp);
    }


    public virtual int AddCalculation(int input, ElementType elementType)
    {
        int temp = ElementHit(elementType, BuffManager.BuffActNum(Buff.Rupture, BuffManager.BuffActNum(Buff.Wet, input)));
        return temp;
    }

    // 근거리 공격 피격자 계산
    public virtual int AddMeleeCalculation(int input, ElementType elementType)
    {
        int temp = ElementHit(elementType, BuffManager.BuffActNum(Buff.Fatigue, BuffManager.BuffActNum(Buff.Wet, input)));

        if (BuffManager.BuffNumber(Buff.Stigma) != 0)
        {
            temp = temp * 150 / 100;
        }

        if (BuffManager.BuffNumber(Buff.Blur) != 0)
        {
            return 1;
        }

        return Mathf.Max(1, temp);
    }

    // 원거리 공격 시전자 계산
    public virtual int casterCalculation(ElementType element, int input, bool isReversed = false)
    {
        Line effectiveLine;

        if (isReversed)
        {
            if (line == Line.Front)
            {
                effectiveLine = Line.Back;
            }
            else
            {
                effectiveLine = Line.Front;
            }
        }
        else
        {
            effectiveLine = line;
        }

        int temp = LineCal(
            effectiveLine,
            elementForce.Attack(
                element,
                BuffManager.BuffActNum(Buff.Shock, BuffManager.BuffActNum(Buff.Force, input))
            )
        );

        if (temp < 0)
        {
            temp = 0;
        }

        return temp;
    }

    // 근거리 공격 시전자 계산
    public virtual int casterMeleeCalculation(ElementType element, int input, bool isReversed = false)
    {
        Line effectiveLine;

        if (isReversed)
        {
            if (line == Line.Front)
            {
                effectiveLine = Line.Back;
            }
            else
            {
                effectiveLine = Line.Front;
            }
        }
        else
        {
            effectiveLine = line;
        }

        int temp = elementForce.Attack(element, BuffManager.BuffActNum(Buff.Weak, BuffManager.BuffActNum(Buff.Strength, input)));

        temp = LineMeleeCal(
            effectiveLine, elementForce.Attack(element, BuffManager.BuffActNum(Buff.Weak, BuffManager.BuffActNum(Buff.Strength, input))));

        if (BuffManager.BuffNumber(Buff.Focus) > 0)
        {
            temp *= 2;
        }

        if (temp < 0)
        {
            temp = 0;
        }

        return temp;
    }

    public virtual int TrueCalculation(int input)
    {
        return Mathf.Max(1, input);
    }


    public virtual int ShieldCalculation(int input)
    {
        int temp = BuffManager.BuffActNum(Buff.Armor, input);

        if (temp < 0)
        {
            temp = 0;
        }

        if (BuffManager.BuffNumber(Buff.Correction) > 0)
        {
            temp = temp * 2;
        }

        return temp;
    }

    public virtual int ForceNumber(int input)
    {
        int temp = input * 2 - BuffManager.BuffActNum(Buff.Force, input);
        return temp;
    }

    public virtual int StrengthNumber(int input)
    {
        int temp = input * 2 - BuffManager.BuffActNum(Buff.Strength, input);
        return temp;
    }


    #endregion

    public virtual int Hp {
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
        }
    }
    public int Shield
    {
        get
        {
            return shield;
        }
        set
        {
            shield = value;
            if (shield < 0)
            {
                shield = 0;
            }
            UISetUp();
        }
    }

    public int ShieldWithoutText
    {
        get
        {
            return shield;
        }
        set
        {
            shield = value;
            if (shield < 0)
            {
                shield = 0;
            }
            BarSetUp();
        }
    }

    //public TextMeshPro hpBar;//
    //public TextMeshPro shieldBar;//




    public BuffManager BuffManager;




    public void SetCell(LineCell cell)
    {
        this.cell = cell;
        UIs.cell = cell;
    }
    public void ResetCell()
    {
        cell = null;
    }


    public virtual void awakeSet()
    {
        //CellTaker.Instance.EnterCell += rendering.OrderUp();

    }


    public virtual void BattleEndStructure()
    {
        if (isTempElement)
        {
            isTempElement = false;
            SetElemental(elementType);
        }

        Debug.Log("EndStructure");
        ShieldWithoutText = 0;
        PredicUIBack();
        BuffManager.BattleEndBuffs();
        rendering.OrderDown();
        TauntLine(false);
        if (cell != null)
        {
            cell.RemoveStructure();
        }
        SetHealPossible();
        
    }

    public virtual void BeforeTurnStart()
    {
        ResetDefense();
    }

    public virtual void FieldIn()
    {

    }
    public virtual void FieldOut()
    {

    }

    public void BuffMinus()
    {
        BuffManager.EveryTurns();
    }


    public virtual void PublicSetUp()
    {
        rendering.UnDistortion();
        state = State.Live;

    }

    public void UISetUp()
    {
        UIs.UISetUp(Hp, shield, MaxHp);
    }
    public void BarSetUp()
    {
        UIs.BarSetUp(Hp, shield, MaxHp);
    }
    
    public void FirstUISetUp()
    {
        UIs.SetUp(Hp, shield, MaxHp);
    }
    

    public void PredicUISetUp(int raw, int input, int percentage, ElementType eType = ElementType.Normal)
    {
        UIs.Predict(input, Hp, Shield, MaxHp, percentage);

        if (element.ElementCal(eType) == 1.5f)
        {
            UIs.ElementEffective();
        }
        UIs.ElementWeakIcon(element.GetStrongAgainst());
        
    }

    public void PredicUIBack()
    {
        UIs.PredictBack();
    }

    public void Slay(Structure Killer)
    {
        Hp = 0;
        DieCheck(Killer);
    }


    public void GetDemage(int num)
    {
        if (Hp > 0)
        {

            if (BuffManager.BuffNumber(Buff.Blur) != 0)
            {
                num = 0;
            }


            if (BuffManager.BuffNumber(Buff.Invincible) != 0)
            {
                BuffManager.GiveBuff(Buff.Invincible, -1);
                num = 0;
            }

            if (BuffManager.BuffNumber(Buff.Deception) != 0)
            {
                if (num <= BuffManager.BuffNumber(Buff.Deception))
                {
                    num = 0;
                }
            }

            if (BuffManager.BuffNumber(Buff.Void) != 0)
            {
                BuffManager.GiveBuff(Buff.Corruption, num);
                num = 0;
            }

            if (num > Shield)
            {
                Hp -= (num - Shield);
                Shield = 0;
            }
            else
            {
                Shield -= num;
            }
            HpReduce?.Invoke(null);
        }
    }

    public void GetDemageByCaster(int num, Structure Attacker, bool isMelee = false, bool isPiercing = false)
    {
        if (Hp > 0)
        {

            if (BuffManager.BuffNumber(Buff.Invincible) != 0)
            {
                BuffManager.GiveBuff(Buff.Invincible, -1);
                num = 0;
            }

            if (BuffManager.BuffNumber(Buff.Deception) != 0)
            {
                if (num <= BuffManager.BuffNumber(Buff.Deception))
                {
                    num = 0;
                }
            }

            if (BuffManager.BuffNumber(Buff.Void) != 0)
            {
                BuffManager.GiveBuff(Buff.Corruption, num);
                num = 0;
            }

            if (isPiercing)
            {
                Hp -= num;
            }
            else
            {
                if (num > Shield)
                {
                    Hp -= (num - Shield);
                    Shield = 0;
                }
                else
                {
                    Shield -= num;
                }
            }


            //Attacker.AttackingEvent(this);

            Hit?.Invoke(Attacker);
            if (isMelee)
            {
                MeleeHit?.Invoke(Attacker);
            }
            Attacker.AttackingEvent(this);
            GlobalEventManager.Instance.OnAnyoneHit(this, Attacker);

            HpReduce?.Invoke(Attacker);
        }
    }
    public void GetDemageTogether(int num)
    {
        if (Hp > 0)
        {


            if (BuffManager.BuffNumber(Buff.Invincible) != 0)
            {
                BuffManager.GiveBuff(Buff.Invincible, -1);
                num = 0;
            }

            if (BuffManager.BuffNumber(Buff.Deception) != 0)
            {
                if (num <= BuffManager.BuffNumber(Buff.Deception))
                {
                    num = 0;
                }
            }

            if (BuffManager.BuffNumber(Buff.Void) != 0)
            {
                BuffManager.GiveBuff(Buff.Corruption, num);
                num = 0;
            }

            if (num > Shield)
            {
                Hp -= (num - Shield);
                Shield = 0;
            }
            else
            {
                Shield -= num;
            }
        }
    }

    public void GetDemageByCasterTogether(int num, Structure Attacker)
    {
        if (Hp > 0)
        {

            if (BuffManager.BuffNumber(Buff.Invincible) != 0)
            {
                BuffManager.GiveBuff(Buff.Invincible, -1);
                num = 0;
            }

            if (BuffManager.BuffNumber(Buff.Deception) != 0)
            {
                if (num <= BuffManager.BuffNumber(Buff.Deception))
                {
                    num = 0;
                }
            }

            if (BuffManager.BuffNumber(Buff.Void) != 0)
            {
                BuffManager.GiveBuff(Buff.Corruption, num);
                num = 0;
            }

            if (num > Shield)
            {
                Hp -= (num - Shield);
                Shield = 0;
            }
            else
            {
                Shield -= num;
            }
        }
    }

    public void AfterHit(Structure Attacker, bool isMelee = false)
    {
        Hit?.Invoke(Attacker);
        if (isMelee)
        {
            MeleeHit?.Invoke(Attacker);
        }
        Attacker.AttackingEvent(this);
        GlobalEventManager.Instance.OnAnyoneHit(this, Attacker);

        HpReduce?.Invoke(Attacker);
    }

    public void AfterHit()
    {
        HpReduce?.Invoke(null);
    }

    public int DemageCheck(int num)
    {
        int demage = num;
        return demage;
    }


    public void UpShield(int num)
    {
        if (BuffManager.BuffNumber(Buff.ShieldInsteadHeal) != 0)
        {
            HealSelf(num);
            return;
        }

        Shield += num;
    }

    public void DownShield(int num)
    {
        if (Shield >= num)
        {
            ShieldWithoutText -= num;
        }
        else
        {
            ShieldWithoutText = 0;
        }
    }

    public bool isHealPossible = true;
    public bool isDebuffUsable = false;

    public void SetHealPossible()
    {
        isHealPossible = true;
        isDebuffUsable = false;
    }


    public void HealSelf(int num)
    {
        if (BuffManager.BuffNumber(Buff.Promote) != 0)
        {
            num *= 2;
        }

        if (BuffManager.BuffNumber(Buff.Depletion) != 0)
        {
            return;
            num = 0;
        }

        if (!isHealPossible)
        {
            return;
            num = 0;
        }

        int tempHp = Hp + num; // 먼저 더함

        if (tempHp > MaxHp)
        {
            if (BuffManager.BuffNumber(Buff.Mutation) != 0)
            {
                if (TurnManager.Instance.turn == ETurn.Myturn ||
                    TurnManager.Instance.turn == ETurn.EnemyTurn ||
                    TurnManager.Instance.turn == ETurn.AlliesTurn)
                {
                    // 오버힐 허용 → 그대로 tempHp 유지
                }
                else
                {
                    tempHp = MaxHp; // 오버힐 불허 → 클램프
                }
            }
            else
            {
                tempHp = MaxHp; // 오버힐 불허
            }
        }

        Hp = tempHp; // 여기서만 UI 호출


    }


    public void HpDemage(int num)
    {
        if (Hp > 0)
        {
            if (BuffManager.BuffNumber(Buff.Blur) != 0)
            {
                num = 1;
            }

            if (BuffManager.BuffNumber(Buff.Invincible) != 0)
            {
                BuffManager.GiveBuff(Buff.Invincible, -1);
                num = 0;
            }

            if (BuffManager.BuffNumber(Buff.Deception) != 0)
            {
                if (num <= BuffManager.BuffNumber(Buff.Deception))
                {
                    num = 0;
                }
            }

            Hp -= num;
            HpReduce?.Invoke(null);
        }
    }
    public void GiveBuff(int input, Buff buff, int add = 0)
    {
        if (buff == Buff.Force)
        {
            if (BuffManager.BuffNumber(Buff.Amplification) != 0)
            {
                input *= 2;
            }

            if (BuffManager.BuffNumber(Buff.StrengthInsteadForce) != 0)
            {
                BuffManager.GiveBuff(Buff.Strength, input + add);
                return;
            }
        }

        if (buff == Buff.Strength)
        {
            if (BuffManager.BuffNumber(Buff.ForceInsteadStrength) != 0)
            {
                BuffManager.GiveBuff(Buff.Force, input + add);
                return;
            }
        }

        BuffManager.GiveBuff(buff ,input + add);
        //SetBuff?.Invoke();
    }
    public void SetBuffInput(int input, Buff buff)
    {
        BuffManager.SetBuff(buff ,input);
    }

    public void GetTaunt(bool check)
    {

        rendering.SetTaunt(check);
    }

    public void TauntLine(bool check)
    {
        rendering.TauntLineSet(check);
    }

    public void HpManu(int num)
    {
        int tempHp = Hp + num; // 먼저 더함

        if (tempHp > MaxHp)
        {
            if (BuffManager.BuffNumber(Buff.Mutation) != 0)
            {
                if (TurnManager.Instance.turn == ETurn.Myturn ||
                    TurnManager.Instance.turn == ETurn.EnemyTurn ||
                    TurnManager.Instance.turn == ETurn.AlliesTurn)
                {
                    // 오버힐 허용 → 그대로 tempHp 유지
                }
                else
                {
                    tempHp = MaxHp; // 오버힐 불허 → 클램프
                }
            }
            else
            {
                tempHp = MaxHp; // 오버힐 불허
            }
        }

        Hp = tempHp; // 여기서만 UI 호출
    }
    public void MaxHpManu(int num, bool isPercent = false)
    {
        if (isPercent)
        {
            int increase = MaxHp * num / 100;
            increase = num > 0 ? Mathf.Max(1, increase) : Mathf.Min(-1, increase); // 양수면 최소 1, 음수면 최대 -1
            MaxHp += increase;
            return;
        }
        MaxHp += num;
    }


    public void SetMaxHp(int num)
    {
        MaxHp = num;
    }

    public void SetHp(int num)
    {
        Hp = num;
    }

    public void MoveEvent(LineCell before, LineCell after)
    {
        Move?.Invoke(before, after);
    }
    public void KillEvent(Structure target)
    {
        Kill?.Invoke(target);

        GlobalEventManager.Instance.OnAnyoneKill(target, this);
    }
    public void MeleeEvent()
    {
        Melee?.Invoke();
    }
    public void DieEvent(Structure killer)
    {
        Die?.Invoke(killer);
    }
    
    public void AttackingEvent(Structure target)
    {
        AttackStructure?.Invoke(target);
    }
    
    public virtual void DieCheck(Structure killer)
    {
        if (Hp <= 0)
        {
            Hp = 0;
        }
        state = State.Die;
        BattleEndStructure();
    }

    

    public void ResetDefense()
    {
        if (BuffManager.BuffNumber(Buff.Wall) != 0)
        {

        }
        else
        {
            ShieldWithoutText = 0;
        }
    }

    public void GetLine(Line line)
    {
        this.line = line;
    }


    public void PortraitSetup(Portrait portrait, bool IsEnemy)
    {
        portraitMaker.SetUp(portrait, IsEnemy);
    }

    public void SetHide(bool check)
    {
        rendering.SetHide(check);
        portraitMaker.SetHide(check);
    }
    public void SetStigma(bool check)
    {
        rendering.SetStigma(check);
    }
    public void SetBlur(bool check)
    {
        rendering.SetBlur(check);
    }
    public void SetSleep(bool check)
    {
        rendering.SetSleep(check);
    }

    public void BuffUIOn(bool check)
    {
        //BuffManager.buffUIManager.SetAlphaBuff(check);
    }


    public virtual void PlayAnimation(string parameter, bool value)
    {

    }

    public Vector3 Flip(Vector3 scale)
    {
        if (!isEnemy)
        {
            Vector3 current = scale;
            if (current.x < 0)
            {
                return current;
            }
            current.x = current.x * -1;
            return current;
        }
        return scale;
    }

    public virtual bool IsEquipped(int relicNumber)
    {
        return false;
    }

    public void SetElemental(ElementType eType)
    {
        switch (eType)
        {
            case ElementType.Normal:
                elementalIcon.sprite = InformationCarrier.Instance.ElementIcons[0];
                break;

            case ElementType.Fire:
                elementalIcon.sprite = InformationCarrier.Instance.ElementIcons[1];
                break;

            case ElementType.Water:
                elementalIcon.sprite = InformationCarrier.Instance.ElementIcons[2];
                break;

            case ElementType.Earth:
                elementalIcon.sprite = InformationCarrier.Instance.ElementIcons[3];
                break;

            case ElementType.Wind:
                elementalIcon.sprite = InformationCarrier.Instance.ElementIcons[4];
                break;

            case ElementType.Lightning:
                elementalIcon.sprite = InformationCarrier.Instance.ElementIcons[5];
                break;

        }
    }

    public void OnMouseEnter()
    {
        if (cell != null)
        {
            cell.OnMouseEnter();
        }
    }

    public void OnMouseOver()
    {
        if (cell != null)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            cell.OnMouseOver();
        }
    }

    public void OnMouseExit()
    {
        if (cell != null)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            cell.OnMouseExit();
        }
    }
    private LineCell grabbedCell;
    public void SetDragCell(LineCell ownerCell)
    {
        cell = ownerCell;
    }


    public void OnMouseDown()
    {
        if (cell == null) return;

        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // 2) 드래그 시작 전 원본 셀 보관
        grabbedCell = cell;

        // 3) 원본 셀의 Down 로직 호출
        grabbedCell.OnMouseDownByStructure();
    }

    public void OnMouseUp()
    {
        if (grabbedCell == null) return;

        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // 2) 보관된 원본 셀의 Up 로직 호출
        grabbedCell.OnMouseUp();

        // 3) 다음 드래그를 위해 보관 필드 해제
        grabbedCell = null;
    }
}
