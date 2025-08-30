using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;
using UnityEngine.XR;
using DG.Tweening;
using Unity.Burst.Intrinsics;
using UnityEngine.UI;
using TMPro;


public class HeroSkill : MonoBehaviour
{
    Activator activator = new Activator();

    //public PairSet sets;

    public RectTransform pos;

    public PropertyGetter getter;

    //Vector3 start = new Vector3(7.65f, 1.65f, 1f);
    [SerializeField] LineRenderer line;
    [SerializeField] LineDraw linedraw;

    Type type;

    int cost = 1;

    CardCellManu cardCell = new CardCellManu();

    public bool isUsed = true;

    public GameObject outLine;

    public UIBasic left;
    public UIBasic right;

    public UIToolTipHandle skillToooltip;

    public CardDescription cardDescription;

    public Image skillIcon;

    public TextMeshProUGUI costNumber;

    private void Awake()
    {
        CellTaker.Instance.EnterCell += TargetMouseEnter;
        CellTaker.Instance.OverCell += TargetMouseOver;
        CellTaker.Instance.ExitCell += TargetMouseExit;

        //start = Utils.RectToWorld(pos);
    }

    private void Update()
    {
        if (isDrag)
        {
            Drag();
        }

        if (IsPossible())
        {
            SetOutline(true);
        }
        else
        {
            SetOutline(false);
        }
    }

    public Locker locker;


    void SetOutline(bool check)
    {
        outLine.SetActive(check);
    }

    Sequence sequence;
    public void SetUse(bool check)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }

        sequence = DOTween.Sequence();

        if (check)
        {
            if (!isUsed)
            {
                AudioManager.Instance.Play("HeroSkill");
                sequence.AppendCallback(() => left.Open(-50f, 0f, 0.4f));
                sequence.AppendCallback(() => right.Open(50f, 0f, 0.4f));
                

                isUsed = true;
            }

        }
        else
        {
            isUsed = false;
            sequence.AppendCallback(() => left.Close(-50f, 0f, 0.6f));
            sequence.AppendCallback(() => right.Close(50f, 0f, 0.6f));
        }
        

    }


    public void Setup(int index)
    {
        Property property = AddressableManager.Instance.GetCached<PropertySO>("HeroSkillSO").Property[index];
        Property newTemp = Instantiate(property);
        getter.SetUp(newTemp);
        //SetTooltip();

        cardDescription = new CardDescription(newTemp.pairs, 0, newTemp.PrivateDescription, newTemp);

        skillIcon.sprite = newTemp.sprite;
        SetCost();
    }

    public void Active(LineCell target, Structure caster, CombatType combat, Type type)
    {
        //CellOff(target);

        SetUse(true);
        cardCell.CellOff(getter, targetCell);
        getter.Active(target, caster);
        GlobalEventManager.Instance.OnHeroSkillUse();
        EnemyManager.Instance.IfBattleEnd();
    }

    public void Enforce()
    {
        getter.property.Reinforce(1);
        getter.enforce = getter.property.enforce;
        getter.SetLimit();
        SetCost();
        cardDescription.SetEnforce(1, getter.property.PrivateDescription);
    }
    public void BattleEnd()
    {
        getter.property.enforce = 0;
        getter.enforce = getter.property.enforce;
        getter.SetLimit();
        SetCost();
        cardDescription.SetEnforce(0, getter.property.PrivateDescription);
    }

    public void SetCost()
    {
        costNumber.text = getter.property.Cost.ToString();
    }


    bool IsPossible()
    {
        if (locker.isLocked)
        {
            return false;
        }

        if (TurnManager.Instance.turn == ETurn.Myturn)
        {
            if (PlayerManager.Instance.ManaCheck(cost))
            {
                if (!isUsed)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public void OnClickEnter()
    {
        SetTooltip();
    }

    public void OnClickDown()
    {
        if (IsPossible())
        {
            if (!isDrag)
            {
                isDrag = true;
                AudioManager.Instance.Play("CardHandle", PlayType.Loop, true);
            }

        }
    }

    public void OnClickUp()
    {
        if (isDrag)
        {
            isDrag = false;

            linedraw.SetActive(false);


            if (getter.type == Type.Attack)
            {
                if (targetCell != null)
                {
                    if (target != null)
                    {
                        if (targetCell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                        {
                            PlayerManager.Instance.PlayerMpManu(-getter.property.Cost);
                            Active(targetCell, PlayerManager.Instance.pStructure, CombatType.Ranged, Type.Attack);

                            TutorialManager.Instance.ExecuteFlag("HeroSkillTipOff");
                        }
                    }
                    
                }
            }
            else if (getter.type == Type.TargetSpell)
            {
                if (targetCell != null)
                {
                    if (targetCell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                    {
                        PlayerManager.Instance.PlayerMpManu(-getter.property.Cost);
                        Active(targetCell, PlayerManager.Instance.pStructure, CombatType.Ranged, Type.TargetSpell);

                        TutorialManager.Instance.ExecuteFlag("HeroSkillTipOff");
                    }
                }
            }


            target = null;
            targetCell = null;


            cardCell.RangeCellOut(getter);
            AudioManager.Instance.Stop("CardHandle", true);
        }
        
    }


    bool isDrag;
    void Drag()
    {
        Vector3 mousePos = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 1f);
        Vector3 start = Utils.RectToWorld(pos);

        if (getter.type == Type.Attack)
        {
            linedraw.SetActive(true);
            linedraw.DrawCurve(start, mousePos);
            if (target != null && targetCell.IsActive())
            {
                if (targetCell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                {
                    linedraw.SetColor(true);
                }
                else
                {
                    linedraw.SetColor(false);
                }
            }
            else
            {
                linedraw.SetColor(false);
            }
        }
        else if (getter.type == Type.Spell)
        {


        }
        else
        {
           // cardCell.RangeCellChoice(getter);
            linedraw.SetActive(true);
            //linedraw.DrawCurve(SelectCard.obj.originTrs.pos, mousePos);
            linedraw.DrawCurve(start, mousePos);

            if (targetCell != null)
            {
                if (cardCell.IsPossible(getter, targetCell))
                {
                    linedraw.SetColor(true);
                }
                else
                {
                    linedraw.SetColor(false);
                }
            }
            else
            {
                linedraw.SetColor(false);
            }

        }
        cardCell.RangeCellChoice(getter);

    }

    Structure target;
    LineCell targetCell;


    public LineCell OnCell;

    public void TargetMouseEnter(LineCell cell)
    {
        OnCell = cell;
        if (getter.type == Type.Attack)
        {

            if (getter != null)
            {
                if (cardCell.IsPossible(getter))
                {
                    switch (getter.ctarget)
                    {
                        case CardTarget.All:
                            //targetCell = cell;
                            if (isDrag)
                            {
                                targetCell = cell;

                                if (cell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                                {
                                    //SelectCard.SetTarget(target);
                                    cardCell.CellChoice(getter, targetCell);
                                }

                                target = cell.GetStructure();
                            }
                            break;
                        case CardTarget.Enemy:
                            if (cell.row != PlayerManager.Instance.row)
                            {
                                //targetCell = cell;
                                if (isDrag)
                                {
                                    targetCell = cell;

                                    if (cell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                                    {
                                        //SelectCard.SetTarget(target);
                                        cardCell.CellChoice(getter, targetCell);
                                    }

                                    target = cell.GetStructure();
                                }
                            }
                            break;
                        case CardTarget.Allies:
                            if (cell.row == PlayerManager.Instance.row)
                            {
                                //targetCell = cell;
                                if (isDrag)
                                {
                                    targetCell = cell;

                                    if (cell.TauntCheck(PlayerManager.Instance.pStructure.cell))
                                    {
                                        //SelectCard.SetTarget(target);
                                        cardCell.CellChoice(getter, targetCell);
                                    }

                                    target = cell.GetStructure();
                                }
                            }
                            break;
                    }
                }

            }



        }

    }


    public void TargetMouseOver(LineCell cell)
    {
        if (isDrag)
        {
            if (cardCell.IsPossible(getter, cell))
            {
                targetCell = cell;
                Structure structure = cell.GetStructure();
                if (structure != null)
                {
                    this.target = structure;
                }
                else
                {
                    this.target = null;
                }
            }
        }
    }

    public void TargetMouseExit(LineCell cell)
    {
        if (isDrag)
        {
            cardCell.CellOff(getter, targetCell);
        }

        targetCell = null;
        this.target = null;
    }

    //LocalizationManager.GetLocalizedText(HeroSkill-Header);
    
    void SetTooltip()
    {
        TooltipContent bankInterest = new TooltipContent();

        bankInterest.header = string.Format(LocalizationManager.GetLocalizedText("HeroSkill-Header"), LocalizationManager.GetLocalizedText(getter.property.Name));

        bankInterest.content = cardDescription.Format(null, false);

        bankInterest.frontImage = getter.property.sprite;

        skillToooltip.SetAddTooltip(bankInterest);
    }
}
