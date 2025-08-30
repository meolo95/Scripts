using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;
using UnityEngine.EventSystems;
using System.Threading.Tasks;
using System.Linq;
using System.Xml;


public class Trs
{
    public Vector3 pos;
    public Vector3 scl;
    public Quaternion rot;

    public Trs(Vector3 pos, Vector3 scl, Quaternion rot)
    {
        this.pos = pos;
        this.scl = scl;
        this.rot = rot;
    }

}

public enum Opum { Operatable, Non }

public class CardStructure : PropertyGetter
{




    [SerializeField] TextMeshPro description;
    //[SerializeField] TextMeshPro enforceText;

    public CardRender cardRender;

    public CardDescription cardDescription;
    //string PDescription;

    //public int manaCost;

    public CardObject obj;

    //public Trs originTrs;

    //public Move move;

    //public bool isLarge;

    public bool isOpr2t = false;

    //public Structure target;
    


    public bool isSelectable = false;

    Opum opum = Opum.Non;


    public CardIcon icon;


    public Dissolve dissolve;


    //StructureAction action = new StructureAction();


    private void Awake()
    {
        //move = new Move(gameObject.transform);
    }

    public void SetIcon(CombatType type, ElementType eType)
    {
        icon.SetUp((int)type, (int)eType);
    }

    public override void SetUp(Property property, bool isQueueable = true)
    {
        base.SetUp(property);

        obj.SetUp(isQueueable);

        cardRender.Setup(property);

        cardDescription = new CardDescription(sets, enforce, property.PrivateDescription, property);
        DescriptionSetUp(null);

        SetIcon(property.combat, property.cardElemental);
    }


    public void AddSetUp(int enforce)
    {
        this.enforce = enforce;
        cardRender.Setup(property);
        cardDescription.AddSetUp(enforce);
        DescriptionSetUp(null);
    }

    public void SetOff()
    {
        property.SetCostOnlyTurn(false);
    }

    public void SetCost(int cost, bool isDuringBattle = false)
    {
        if (isDuringBattle)
        {
            property.SetCostOnlyTurn(false);
            property.Cost = cost;
        }
        else
        {
            property.SetCostOnlyTurn(true);
            property.TempCost = cost;
        }
        DescriptionSetUp(null);
        cardRender.SetCost(property.Cost, property.IsCostChanged());
    }

    //public bool isInitiation;

    public void AddCost(int cost, bool isDuringBattle = false)
    {
        if (isDuringBattle)
        {
            property.SetCostOnlyTurn(false);
            property.Cost += cost;
        }
        else
        {
            property.SetCostOnlyTurn(true);
            property.TempCost += cost;
        }

        DescriptionSetUp(null);
        cardRender.SetCost(property.Cost, property.IsCostChanged());
    }


    public void Fade(float time, float delay, CardStructure card)
    {
        dissolve.Fade(time, delay, card);
    }

    public void FadeBack()
    {
        dissolve.FadeBack();
    }

    public void Brightness()
    {
        dissolve.Brightness(PlayerManager.Instance.ManaCheck(property.Cost));
    }
    public void OutLine()
    {
        if (property.isCurse)
        {
            dissolve.OutLinedPurple();
        }
        else
        {
            dissolve.OutLined(PlayerManager.Instance.ManaCheck(property.Cost) && IsPossibleClick(ClickLimit, caster) && opum == Opum.Operatable, IsEffective());
        }
    }

    public void MRIconSet()
    {
        if (property.combat == CombatType.Ranged)
        {
            if (caster.line == Line.Back)
            {
                icon.MRIconEmphasize(0);
                return;
            }
        }

        if (property.combat == CombatType.Melee)
        {
            if (caster.line == Line.Front)
            {
                icon.MRIconEmphasize(1);
                return;
            }
        }

        icon.MRIconEmphasize(2);
    }

    public void CostColor()
    {


    }

    public bool IsPossibleClick(CardLimit ClickLimit, Structure caster)
    {
        if (ClickLimit != null)
        {
            if (ClickLimit.IsPossible(CardManager.Instance.OnCell, caster))
            {
                return true;
            }
            return false;
        }
        else
        {
            return true;
        }
    }
    public bool IsEffective()
    {
        if (combat == CombatType.Melee)
        {
            if (caster.cell == null)
            {
                return false;
            }
            if (MeleeTargeting() != null)
            {
                return true;
            }
            return false;
        }
        return false;
    }

    


    private void Update()
    {
        DescriptionSetUp(null);

        OutLine();

        Brightness();

        MRIconSet();
    }

    public void Use()
    {
        ObjectPool.Instance.Push(gameObject, "CardBoard");
    }
    public void UseInvoke(float timer)
    {
        obj.SetQueueable(false);
        Invoke("Use", timer);
    }

    public bool IsOperatable(bool check)
    {
        return opum == Opum.Operatable;
    }



    public void OpInvoke(float timer, bool check)
    {
        if (timer == 0f)
        {
            if (check)
            {
                OperatableT();
            }
            else
            {
                
                OperatableF();
            }
            return;
        }

        if (check)
        {
            Invoke("OperatableT", timer);
        }
        else
        {
            
            Invoke("OperatableF", timer);
        }
    }

    public void OperatableT()
    {
        opum = Opum.Operatable;
        obj.SetEnable(true);
    }
    public void OperatableF()
    {
        //obj.SetQueueable(false);
        opum = Opum.Non;
        //obj.SetEnable(false);
    }

    






    

    

    public void DescriptionSetUp(Structure target)
    {
        description.text = cardDescription.FormatRemovedBrackets(target);
    }
    
    

    Vector3 HandIndex()
    {
        Vector3 temp = CardManager.Instance.CardPos(this).pos;
        return temp;
    }



    public void TooltipOn()
    {
        if (TurnManager.Instance.turn != ETurn.ReadyTurn && opum == Opum.Operatable)
        {
            ToolTipManager.Instance.KeywordsCheck(cardDescription.StringOnly(), HandIndex());
        }
    }

    public void TooltipOff()
    {
        ToolTipManager.Instance.HideAllTooltip();
    }





    #region OnMouse

    void OnMouseEnter()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (!CardManager.Instance.isDrag)
            {
                if (IsOperatable(true))
                {
                    TooltipOn();
                }
            }
            AudioManager.Instance.Play("HandCardOn");
        }

    }

    void OnMouseOver()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            CardManager.Instance.CardMouseOver(this);
            //TooltipOn();
        }
        
    }

    void OnMouseExit()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            CardManager.Instance.CardMouseExit(this);
            TooltipOff();
        }
    }
    private void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (TurnManager.Instance.turn == ETurn.Myturn)
            {
                CardManager.Instance.CardMouseDown(this);
                TooltipOff();
            }
            
        }
    }
    private void OnMouseUp()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (TurnManager.Instance.turn == ETurn.Myturn)
            {
                CardManager.Instance.CardMouseUp(this);
            }
        }
    }
    #endregion

}


