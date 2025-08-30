using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public enum EnemyState { Attack, Shield, Curse, Bless, AttackHybrid, ShieldHybrid, Random, Melee}

public enum LineSelect { Random, FrontF, BackF, FrontE, BackE, F, E, None }


public enum Targeting { Random, Weak, Strong, Low, Most, MySelf, Player, FrontM, None, MostGathered}

public interface IBehavior
{
    void Behavior(bool condition);
}

[System.Serializable]
public class EnemyActives
{
    //public ActivePair<Triple<ActivePair<AbActive, int>[], LineSelect, Targeting>, EnemyState> actives;
    string attribute;
    string code;
    string activeType;
    string addNumber;

    public void Setup(string activeType, string addNumber, string attribute, string code)
    {
        this.activeType = activeType;
        this.addNumber = addNumber;
        this.attribute = attribute;
        this.code = code;
    }


    public string FrontCode
    {
        get
        {
            string front = "EnemyBehavior" + "-" + attribute + "Behavior" + code + "-" + activeType + addNumber;
            return front;
        }
    }

    public string Header
    {
        get
        {
            string header = FrontCode + "-" + "Header";
            return header;
        }
    }

    public string PrivateDescription
    {
        get
        {
            string description = FrontCode + "-" + "Description";
            return description;
        }
    }


    public Triple<Pair<AbActive, int>[], LineSelect, Targeting> actives;
    public CombatType combat;
    public EnemyState NextState;
    public Type type;
    public CardLimit[] Limit;
}

public abstract class EnemyBehavior : ScriptableObject
{
    public EnemyState state;
    protected EnemyStructure caster;

    protected List<Structure> targets;
    protected List<Structure> allies;

    //protected List<Structure> FrontTargets;
    //protected List<Structure> BackTargets;

    //protected List<Structure>[] Targets;
    //protected List<Structure>[] Allies;


    Row TargetRow;
    Row AlliesRow;

    [SerializeField] string attributeCode;
    [SerializeField] string code;

    //protected List<Structure> FrontAllies;
    //protected List<Structure> BackAllies;

    public Structure CurrentTarget;
    public List<Structure> CurrentLine;

    public EnemyActives[] AttackActives;
    public EnemyActives ShieldActives;
    public EnemyActives CurseActives;
    public EnemyActives BlessActives;
    public EnemyActives AttackHybridActives;
    public EnemyActives ShieldHybridActives;
    public EnemyActives[] MoveActives;
    public EnemyActives[] MeleeActives;

    public EnemyActives CurrentActives;

    EnemyActives SleepActives = new EnemyActives
    {
        combat = CombatType.None,
        NextState = EnemyState.Random,
        type = Type.None,
        Limit = new CardLimit[0]
    };


    public bool IsAfterBehavior;

    //public Pair<AbActive, int>[] CurrentActives;

    //public StructureAction action = new StructureAction();

    Activator activator = new Activator();

    EnemyTargeting targeting = new EnemyTargeting();

    public MovingType movingType;

    public virtual void SetUp
        (EnemyStructure caster, List<Structure> targets, List<Structure> allies, Row TargetRow, Row AlliesRow)
    {
        this.caster = caster;
        this.targets = targets;
        this.allies = allies;
        this.caster = caster;
        this.TargetRow = TargetRow;
        this.AlliesRow = AlliesRow;
        targeting.SetUp(caster);
        IconAwake();
        IsAfterBehavior = true;
        SetCode();
        actDescription = new ActiveDescription(caster);
    }

    public void SetCode()
    {
        for (int i = 0; i < AttackActives.Length; i++)
        {
            AttackActives[i].Setup("AttackActives", "-" + i.ToString("D3"), attributeCode, code);
        }

        ShieldActives.Setup("ShieldActives", "", attributeCode, code);
        CurseActives.Setup("CurseActives", "", attributeCode, code);
        BlessActives.Setup("BlessActives", "", attributeCode, code);
        AttackHybridActives.Setup("AttackHybridActives", "", attributeCode, code);
        ShieldHybridActives.Setup("ShieldHybridActives", "", attributeCode, code);

        for (int i = 0; i < MoveActives.Length; i++)
        {
            MoveActives[i].Setup("MoveActives", "-" + i.ToString("D3"), attributeCode, code);
        }

        for (int i = 0; i < MeleeActives.Length; i++)
        {
            MeleeActives[i].Setup("MeleeActives", "-" + i.ToString("D3"), attributeCode, code);
        }
    }




    public void FieldIn()
    {
        GlobalEventManager.Instance.AnyoneDie += reTarget;
        GlobalEventManager.Instance.HideOrTaunt += reTargetByHideOrTaunt;
        GlobalEventManager.Instance.Move += reTargetByHideOrTaunt;

        count = 0;
        meleeCount = 0;
        isFirst = true;
    }
    public void FieldOut()
    {
        GlobalEventManager.Instance.AnyoneDie -= reTarget;
        GlobalEventManager.Instance.HideOrTaunt -= reTargetByHideOrTaunt;
        GlobalEventManager.Instance.Move -= reTargetByHideOrTaunt;
    }


    public void SettingState()
    {
        StateChanger(state);
    }


    public List<Structure> CellsToStructrues(LineCell[] cells)
    {

        List<Structure> temp = new List<Structure>();
        if (cells == null)
        {
            return temp;
        }
        foreach (var cell in cells)
        {
            if (cell.isActive)
            {
                temp.Add(cell.GetStructure());
            }
        }
        return temp;
    }







    public void SetTarget(Structure target)
    {
        CurrentTarget = target;
    }

    public bool IsEmpty(List<Structure> structures)
    {
        if (structures.Count == 0)
        {
            return true;
        }
        return false;
    }

    public LineCell MeleeTargeting()
    {
        LineCell temp = null;
        foreach (var targetCell in CurrentActives.actives.Key[0].Key.Targets(caster))
        {
            if (targetCell.IsActive())
            {
                temp = targetCell;
                break;
            }
        }
        return temp;
    }

    public void Actives(Pair<AbActive, int>[] actives, LineCell target, Structure caster, CombatType combat, Type type)
    {

        activator.Active(actives, target, caster, combat, type);

        if (caster.state == State.Live)
        {
            movingType.MoveToCell(caster, nextCell);
        }


        EnemyManager.Instance.IfBattleEnd();

    }

    public LineCell nextCell;

    public bool IsWillMove()
    {
        if (nextCell == null)
        {
            return false;
        }
        if (nextCell == caster.cell)
        {
            return false;
        }

        return true;
    }

    public void SetNextCell(LineCell targetCell)
    {
        caster.cell.row.SetPredict(caster, targetCell);
        nextCell = targetCell;
    }

    public void SetNextCell()
    {
        nextCell = null;
        if (movingType != null)
        {
            if (caster.state == State.Live)
            {
                LineCell tempCell = movingType.CheckToCell(caster);

                if (caster.BuffManager.BuffNumber(Buff.Sleep) != 0)
                {
                    return;
                }

                if (tempCell != caster.cell)
                {
                    caster.cell.row.SetPredict(caster, tempCell);
                    nextCell = tempCell;
                }
                else
                {
                    Debug.Log("DontHaveToMove");
                }
            }
        }
    }
    

    public virtual void Behavior()
    {
        switch (state)
        {
            
            case EnemyState.Attack:
                ActiveLine(AttackActives[count]);
                if (caster.state == State.Live)
                {
                    AttackTypeSelect();
                    //StateChanger(AttackActives[count].NextState);
                }

                break;
            case EnemyState.Shield:
                ActiveLine(ShieldActives);
                if (caster.state == State.Live)
                {
                    //StateChanger(ShieldActives.NextState);
                }

                break;
            case EnemyState.Curse:
                ActiveLine(CurseActives);
                if (caster.state == State.Live)
                {
                    //StateChanger(CurseActives.NextState);
                }
                break;
            case EnemyState.Bless:
                ActiveLine(BlessActives);
                if (caster.state == State.Live)
                {
                    //StateChanger(BlessActives.NextState);
                }

                break;
            case EnemyState.AttackHybrid:
                ActiveLine(AttackHybridActives);
                if (caster.state == State.Live)
                {
                    //StateChanger(AttackHybridActives.NextState);
                }

                break;
            case EnemyState.ShieldHybrid:
                ActiveLine(ShieldHybridActives);
                if (caster.state == State.Live)
                {
                    //StateChanger(ShieldHybridActives.NextState);
                }
                break;
            case EnemyState.Melee:
                ActiveLine(MeleeActives[meleeCount]);
                if (caster.state == State.Live)
                {
                    MeleeTypeSelect();
                    //StateChanger(MeleeActives[meleeCount].NextState);
                }
                break;
        }
    }

    public void SetState()
    {
        if (caster != null)
        {
            if (caster.state == State.Live)
            {
                if (caster.BuffManager.BuffNumber(Buff.Sleep) != 0)
                {
                    return;
                }
            }
        }

        if (CurrentActives == SleepActives)
        {
            SettingState();
            return;
        }
        StateChanger(CurrentActives.NextState);
    }

    public void reTarget(Structure target)
    {
        Debug.Log("SomeoneDown!");
        if (CurrentTarget == target)
        {
            //Debug.Log("TargetDown!");
            if (caster.state != State.Live)
            {
                SetTarget(null);
                return;
            }

            if (targets.Count == 0 || allies.Count == 0)
            {
                SetTarget(null);
            }
            else
            {
                if (caster.state == State.Live)
                {
                    Debug.Log("TargetChange!");
                    WhoTarget();
                }
            }
        }

        
    }

    public void reTargetByHideOrTaunt()
    {
        Debug.Log("zero");
        if (CurrentTarget != null)
        {
            if (!CurrentTarget.cell.TauntCheck(caster.cell))
            {
                Debug.Log("one");
                if (targets.Count == 0 || allies.Count == 0)
                {
                }
                else
                {
                    if (caster.state == State.Live)
                    {
                        Debug.Log("two");
                        ActionQueueManager.Instance.EnqueueVoidAction(() => WhoTarget());
                    }
                }
            }
        }
    }

    public void reTargetByHideOrTaunt(LineCell start, LineCell end, Structure target)
    {
        Debug.Log("zero");
        if (CurrentTarget != null)
        {
            if (caster == null)
            {
                return;
            }
            if (caster.cell == null)
            {
                return;
            }

            if (CurrentTarget.state == State.Die)
            {
                CurrentTarget = null;
                if (targets.Count == 0 || allies.Count == 0)
                {
                    return;
                }
                else
                {
                    if (caster.state == State.Live)
                    {
                        ActionQueueManager.Instance.EnqueueVoidAction(() => WhoTarget());
                        return;
                    }
                }
            }

            if (!CurrentTarget.cell.TauntCheck(caster.cell))
            {
                if (targets.Count == 0 || allies.Count == 0)
                {
                }
                else
                {
                    if (caster.state == State.Live)
                    {
                        ActionQueueManager.Instance.EnqueueVoidAction(() => WhoTarget());
                    }
                }
            }
        }
    }


    public virtual void WhoTarget()
    {
        if (caster.state == State.Live)
        {
            if (caster.BuffManager.BuffNumber(Buff.Sleep) != 0)
            {
                CurrentActives = SleepActives;
                SetIcon();
                return;
            }



            switch (state)
            {
                case EnemyState.Attack:

                    CurrentActives = AttackActives[count];
                    GetTarget(AttackActives[count].actives.Value, AttackActives[count].actives.Third);
                    actDescription.SetUp(AttackActives[count].actives.Key, AttackActives[count].Header, AttackActives[count].PrivateDescription);
                    
                    break;
                case EnemyState.Shield:

                    CurrentActives = ShieldActives;
                    GetTarget(ShieldActives.actives.Value, ShieldActives.actives.Third);
                    actDescription.SetUp(ShieldActives.actives.Key, ShieldActives.Header, ShieldActives.PrivateDescription);
                    
                    break;
                case EnemyState.Curse:

                    CurrentActives = CurseActives;
                    GetTarget(CurseActives.actives.Value, CurseActives.actives.Third);
                    actDescription.SetUp(CurseActives.actives.Key, CurseActives.Header, CurseActives.PrivateDescription);
                    
                    break;
                case EnemyState.Bless:

                    CurrentActives = BlessActives;
                    GetTarget(BlessActives.actives.Value, BlessActives.actives.Third);
                    actDescription.SetUp(BlessActives.actives.Key, BlessActives.Header, BlessActives.PrivateDescription);
                    
                    break;
                case EnemyState.AttackHybrid:

                    CurrentActives = AttackHybridActives;
                    GetTarget(AttackHybridActives.actives.Value, AttackHybridActives.actives.Third);
                    actDescription.SetUp(AttackHybridActives.actives.Key, AttackHybridActives.Header, AttackHybridActives.PrivateDescription);
                    
                    break;
                case EnemyState.ShieldHybrid:

                    CurrentActives = ShieldHybridActives;
                    GetTarget(ShieldHybridActives.actives.Value, ShieldHybridActives.actives.Third);
                    actDescription.SetUp(ShieldHybridActives.actives.Key, ShieldHybridActives.Header, ShieldHybridActives.PrivateDescription);
                    
                    break;
                case EnemyState.Melee:

                    CurrentActives = MeleeActives[meleeCount];
                    GetTarget(MeleeActives[meleeCount].actives.Value, MeleeActives[meleeCount].actives.Third);
                    actDescription.SetUp(MeleeActives[meleeCount].actives.Key, MeleeActives[meleeCount].Header, MeleeActives[meleeCount].PrivateDescription);
                    
                    break;
            }
            SetIcon();
        }
        

    }

    public void ActiveLine(EnemyActives Nowactives)
    {
        if (CurrentTarget != null)
        {
            Actives(Nowactives.actives.Key, CurrentTarget.cell, caster, Nowactives.combat, Nowactives.type);
        }
        else
        {
            Actives(Nowactives.actives.Key, null, caster, Nowactives.combat, Nowactives.type);
        }

        isFirst = false;
    }



    public void GetTarget(LineSelect line, Targeting tar)
    {
        if (caster.BuffManager.BuffNumber(Buff.Sleep) != 0)
        {
            SetTarget(null);
            return;
        }


        switch (line)
        {
            case LineSelect.Random:
                if (Utils.Random(50))
                {
                    CurrentLine = CellsToStructrues(targeting.MostCloseCells(TargetRow.AllLine));
                }
                else
                {
                    CurrentLine = CellsToStructrues(targeting.MostFarCells(TargetRow.AllLine));
                }
                break;
            case LineSelect.FrontF:
                CurrentLine = CellsToStructrues(targeting.MostCloseCells(AlliesRow.AllLine));
                break;
            case LineSelect.BackF:
                CurrentLine = CellsToStructrues(targeting.MostFarCells(AlliesRow.AllLine));
                break;
            case LineSelect.FrontE:
                CurrentLine = CellsToStructrues(targeting.MostCloseCells(TargetRow.AllLine));
                break;
            case LineSelect.BackE:
                CurrentLine = CellsToStructrues(targeting.MostFarCells(TargetRow.AllLine));
                break;
            case LineSelect.F:
                CurrentLine = allies;
                break;
            case LineSelect.E:
                CurrentLine = targets;
                break;
            case LineSelect.None:
                CurrentLine = null;
                break;
        }

        switch (tar)
        {
            case Targeting.Random:
                SetTarget(targeting.GetRandomTarget(CurrentLine));
                break;
            case Targeting.Strong:
                SetTarget(targeting.StrongestTarget(CurrentLine));
                break;
            case Targeting.Weak:
                SetTarget(targeting.WeakestTarget(CurrentLine));
                break;
            case Targeting.Low:
                SetTarget(targeting.LowestDefenseTarget(CurrentLine));
                break;
            case Targeting.Most:
                SetTarget(targeting.MostDamagedTarget(CurrentLine));
                break;
            case Targeting.MySelf:
                SetTarget(caster);
                break;
            case Targeting.None:
                CurrentTarget = null;
                break;
            case Targeting.Player:
                CurrentTarget = PlayerManager.Instance.pStructure;
                break;
            case Targeting.FrontM:
                if (targeting.FrontCells(TargetRow) == null)
                {
                    CurrentLine = CellsToStructrues(targeting.MostCloseCells(TargetRow.AllLine));
                    SetTarget(targeting.GetRandomTarget(CurrentLine));
                }
                else
                {
                    SetTarget(targeting.FrontCells(TargetRow));
                }
                break;

            case Targeting.MostGathered:
                SetTarget(targeting.MostGatheredTarget(CurrentLine, CurrentActives.actives.Key[0].Key.activeTargets));
                break;

        }

    }


    [SerializeField] bool isCertainMelee;

    protected virtual void StateChanger(EnemyState state)
    {
        if (targets.Count != 0)
        {
            if (isCertainMelee)
            {
                if (targeting.IsThereFrontCells(TargetRow) != null)
                {
                    this.state = EnemyState.Melee;
                    return;
                }
            }


            if (state == EnemyState.Random)
            {
                this.state = RandomState();
            }
            else
            {
                if (state == EnemyState.Attack)
                {
                    this.state = AttackSelect();
                }
                else
                {
                    this.state = state;
                }
            }
        }
        
    }

    protected virtual EnemyState RandomState()
    {
        EnemyState temp = EnemyState.Attack;
        int rand = Random.Range(0, 6);

        switch (rand)
        {
            case 0:
                temp = EnemyState.Attack; break;
            case 1:
                temp = EnemyState.Shield; break;
            case 2:
                temp = EnemyState.Curse; break;
            case 3:
                temp = EnemyState.Bless; break;
            case 4:
                temp = EnemyState.AttackHybrid; break;
            case 5:
                temp = EnemyState.ShieldHybrid; break;
        }

        if (state != temp)
        {
            return temp;
            
        }
        else
        {
            return RandomState();
        }
    }

    int count = 0;
    int meleeCount = 0;
    bool isFirst = false;

    public void AttackTypeSelect()
    {
        count++;
        if (count >= AttackActives.Length)
        {
            count = 0;
        }
    }

    public void MeleeTypeSelect()
    {
        meleeCount++;
        if (meleeCount >= MeleeActives.Length)
        {
            meleeCount = 0;
        }
    }

    bool isMeleeUsed;

    public EnemyState AttackSelect()
    {
        if (targeting.IsThereFrontCells(TargetRow) == null)
        {
            isMeleeUsed = false;
            return EnemyState.Attack;
        }
        else
        {
            if (MeleeActives.Length == 0)
            {
                isMeleeUsed = false;
                return EnemyState.Attack;
            }
            else
            {
                if (MeleeActives[meleeCount].actives.Key.Length != 0)
                {
                    if (!isMeleeUsed)
                    {
                        if (isFirst)
                        {
                            if (Utils.Random(1f))
                            {
                                isMeleeUsed = true;
                                return EnemyState.Melee;
                            }
                            else
                            {
                                isMeleeUsed = false;
                                return EnemyState.Attack;
                            }
                        }

                        if (Utils.Random(0.8f))
                        {
                            isMeleeUsed = true;
                            return EnemyState.Melee;
                        }
                        else
                        {
                            isMeleeUsed = false;
                            return EnemyState.Attack;
                        }
                    }
                    else
                    {
                        isMeleeUsed = false;
                        return EnemyState.Attack;
                    }
                }
                else
                {
                    isMeleeUsed = false;
                    return EnemyState.Attack;
                }

            }

            
        }

    }
    

    public void IconAwake()
    {
        caster.icon.sprite = EnemyManager.Instance.sprites[7];
    }

    public virtual void SetIcon()
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => NextBehavior());
    }

    public void NextBehavior()
    {
        caster.SetBehaviorIcon();
    }


    bool isPredicted;

    public void Predict()
    {
        if (isPredicted)
        {
            return;
        }
        isPredicted = true;

        if (CurrentActives.type == Type.Attack)
        {
            if (CurrentTarget != null)
            {
                foreach (var active in CurrentActives.actives.Key)
                {

                    if (!active.Key.Predict(active.Value, CurrentTarget.cell, caster))
                    {
                        break;
                    }
                }
            }
            
        }
        else if (CurrentActives.type == Type.Spell)
        {
            foreach (var active in CurrentActives.actives.Key)
            {
                if (!active.Key.Predict(active.Value, caster))
                {
                    break;
                }
            }
        }
    }


    public void Predict(LineCell cell)
    {
        if (isPredicted)
        {
            return;
        }
        isPredicted = true;

        if (CurrentActives.type == Type.Attack)
        {
            foreach (var active in CurrentActives.actives.Key)
            {

                if (!active.Key.Predict(active.Value, cell, caster))
                {
                    break;
                }
            }

        }
        else if (CurrentActives.type == Type.Spell)
        {
            foreach (var active in CurrentActives.actives.Key)
            {
                if (!active.Key.Predict(active.Value, caster))
                {
                    break;
                }
            }
        }
    }

    public void PredictBack()
    {
        isPredicted = false;
        foreach (var cell in targetCells())
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUIBack();
            }
            cell.Out();
        }
        RangeCellOut();
    }

    public void PredictBack(LineCell onCell)
    {
        isPredicted = false;
        foreach (var cell in targetCells(onCell))
        {
            if (cell.IsActive())
            {
                cell.GetStructure().PredicUIBack();
            }
            cell.Out();
        }
        RangeCellOut();
    }



    public LineCell targetCell()
    {
        if (CurrentTarget == null)
        {
            return null;
        }
        return CurrentTarget.cell;
    }
    
    public List<LineCell> targetCells()
    {
        List<LineCell> temp = new List<LineCell>();
        if (CurrentActives.type == Type.Attack)
        {
            if (CurrentTarget != null)
            {
                foreach (var active in CurrentActives.actives.Key)
                {
                    foreach (var cell in active.Key.Targets(CurrentTarget.cell, active.Key.activeTargets, caster))
                    {
                        if (!temp.Contains(cell))
                        {
                            temp.Add(cell);
                        }
                    }
                }
            }
            
        }
        else if (CurrentActives.type == Type.Spell)
        {
            foreach (var active in CurrentActives.actives.Key)
            {
                foreach (var cell in active.Key.Targets(caster))
                {
                    if (!temp.Contains(cell))
                    {
                        temp.Add(cell);
                    }
                }
            }
        }
        
        return temp;
    }

    public List<LineCell> targetCells(LineCell onCell)
    {
        List<LineCell> temp = new List<LineCell>();
        if (CurrentActives.type == Type.Attack)
        {
            foreach (var active in CurrentActives.actives.Key)
            {
                foreach (var cell in active.Key.Targets(onCell, active.Key.activeTargets, caster))
                {
                    if (!temp.Contains(cell))
                    {
                        temp.Add(cell);
                    }
                }
            }

        }
        else if (CurrentActives.type == Type.Spell)
        {
            foreach (var active in CurrentActives.actives.Key)
            {
                foreach (var cell in active.Key.Targets(caster))
                {
                    if (!temp.Contains(cell))
                    {
                        temp.Add(cell);
                    }
                }
            }
        }

        return temp;
    }

    public IfInRange IsLimittedByRange()
    {
        foreach (var limit in CurrentActives.Limit)
        {
            if (limit is IfInRange range)
            {
                return range;
            }
        }
        return null;
    }

    public void RangeCellChoice()
    {
        if (IsLimittedByRange() != null)
        {
            foreach (var cell in IsLimittedByRange().Targets(caster))
            {
                cell.ChoosenRange(caster);
            }
        }
    }
    public void RangeCellOut()
    {
        if (IsLimittedByRange() != null)
        {
            foreach (var cell in IsLimittedByRange().Targets(caster))
            {
                //cell.Out();
            }
            foreach (var cell in caster.cell.row.AllCells)
            {
                cell.Out();
            }
            foreach (var cell in caster.cell.row.OpposeRow.AllCells)
            {
                cell.Out();
            }
        }
    }



    public ActiveDescription actDescription;

    public TooltipContent Description()
    {
        if (caster != null)
        {
            if (caster.state == State.Live)
            {
                if (caster.BuffManager.BuffNumber(Buff.Sleep) != 0)
                {
                    return actDescription.TooltipSleepActive();
                }
            }
        }

        if (!IsAfterBehavior)
        {
            return actDescription.TooltipBeforeActive();
        }
        return actDescription.TooltipReturn(actDescription.Format(CurrentTarget));
    }

}



