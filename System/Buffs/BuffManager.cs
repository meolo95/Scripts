using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Windows;

public enum Buff { Weak, Fatigue, Burn, Strength, Armor, Force, WhenDrawShield, WhenWindAttack, WhenHitBurn, WhenPlayWind,
    WhenTEGetForce, WhenHitEarthAttack, WhenHitGetShield, WhenHitGiveShieldRandom, WhenDrawRandomShield, WhenTSDraw,
    WhenMoveShield, WhenMoveDraw, FireImmunity, WhenExtinctDraw, WhenExtinctGetShield, WhenExtinctBurnCleaving, WhenExtinctBurns,
    WhenFirePlayExticntActive, Wet, Frozen, BlessingOfCorruption, Corruption, WhenWindPlayCleaving, WhenPlayGetShield, Scar,
    WhenMoveCreateWindCutter, WhenTSGetMana, WhenTSGetBeforeMana, WhenTELoseForce, Shock, WhenTERandomLightning, WhenTSGetArmor,
    WhenTSGetShieldOver, WhenTEShieldCell, WhenTSCellForce, WhenTSHealSelf, WhenHitGetStrength, WhenHitMoveBack, WhenHitMoveUD,
    Taunt, Hide, WhenPlayGetDemage, WhenHitShieldOver, WhenBSShield, Wall, WhenMeShield, HighSpeed, DieGiveBurn, DieLightningAttack,
    DieCleavingShield, WhenHitGetShieldMinus, DieGiveWet, ADGetForce, DieGiveFrozen, WhenHitAttackOver, AMGiveMArmor, AMFrozenAttack,
    AMAttack, WhenMoveAttackRandom, WhenMeleeHealSelf, AMGiveMStrength, AMGiveMForce, AMGiveScar, WhenHitGetForce, ADHealSelf,
    Invincible, Blur, WhenTECleavingMForceStrength, WhenTECleavingMArmor, DieCleavingStrengthForce, Promote, Depletion, Deception,
    Resistance, Protection, WhenTECleavingBurn, WhenTECleavingScar, WhenTECleavingFrozen, Rupture, Bondage, WhenTEShieldFrontCell,
    WhenTSFrontCellForce, WhenBSWallThreeCell, WhenTSHorizonCellForce, AMShield, AMGiveForce, WhenTEShieldCircleCell,
    Correction, WhenTSHealIsolation, WhenTEAttackIsolation, WhenTEIsolationShield, ShieldInsteadHeal,
    ForceInsteadStrength, StrengthInsteadForce, WhenKillHide, Amplification, WhenTEMForceIsolation, Stigma,
    Rejection, Sleep, Piercing, Mutation, Void, Mortality, Curse, Casting, Focus, Dignity, CreateMove, Assassination
}

[System.Serializable]
public class BuffManager
{
    public Dictionary<Buff, Buffs> buffs = new Dictionary<Buff, Buffs>();

    public BuffEffect BuffSprite;

    //public BuffUI[] buffUIs;

    Structure structure;

    public BuffUIManager buffUIManager;

    public void SetUp(Structure structure)
    {
        this.structure = structure;
        buffUIManager.AwakeSetUp();
    }

    public void AwakeBuff(Pair<Buff, int>[] AddBuff)
    {
        foreach (var buff in AddBuff)
        {
            GiveBuff(buff.Key, buff.Value);
        }
    }


    public void BuffAdd(Buff buff)
    {
        foreach (var buffClass in BuffListManager.Instance.buffList.buffs)
        {
            if (buffClass.buff == buff)
            {
                //Buffs newBuff = ScriptableObject.CreateInstance(buffClass.GetType()) as Buffs;
                //newBuff.effect = buffClass.effect;
                //newBuff.thisBuff = buffClass.thisBuff;
                //newBuff.active = buffClass.active;
                //newBuff.newBuff = buffClass.newBuff;
                //newBuff.description = buffClass.description;
                //buffs.Add(newBuff.buff, newBuff);

                Buffs clone = Instantiater.Instance.BuffInstantiate(buffClass);
                buffs.Add(clone.buff, clone);

                break;
            }

        }

        buffs[buff].SetUp(structure);
    }


    public void UIBuffSetUp(Buff buff, int input)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => buffUIManager.UISet(buff, input));
    }

    public void AllBuffSetUp()
    {
        // 모든 buff의 현재 상태를 미리 캡처해서 리스트에 저장
        List<KeyValuePair<Buff, int>> capturedBuffs = new List<KeyValuePair<Buff, int>>();
        foreach (var buff in buffs)
        {
            Buff a = buff.Key;
            int b = buff.Value.Number;
            capturedBuffs.Add(new KeyValuePair<Buff, int>(a, b));
        }
        foreach (var cb in capturedBuffs)
        {
            if (cb.Value == 0)
            {
                buffs.Remove(cb.Key);
            }
        }

        // AllBuff 메서드를 캡처된 데이터와 함께 큐에 추가
        ActionQueueManager.Instance.EnqueueVoidAction(() => AllBuff(capturedBuffs));
    }

    void AllBuff(List<KeyValuePair<Buff, int>> capturedBuffs)
    {
        foreach (var capturedBuff in capturedBuffs)
        {
            Buff key = capturedBuff.Key;
            int temp = capturedBuff.Value;
            //buffUIs[key].UISetUp(temp);
            buffUIManager.UISet(key, temp);
        }
    }


    


    public void EveryTurns()
    {
        List<Buff> buffsToRemove = new List<Buff>();

        foreach (var buff in buffs)
        {
            if (!buff.Value.Minus())
            {
                buffsToRemove.Add(buff.Key);
                buff.Value.SetOff(structure);
            }
        }

        foreach (var buffKey in buffsToRemove)
        {
            buffs.Remove(buffKey);
            UIBuffSetUp(buffKey, 0);
        }
        AllBuffSetUp();

        
    }

    public void BattleEndBuffs()
    {
        foreach (var buff in buffs)
        {
            buff.Value.Number = 0;
            buff.Value.SetOff(structure);

            //buffUIManager.GetBuff(buff.Key);
        }
        AllBuffSetUp();

        
    }


    public void BattleEndBuffsNow()
    {
        buffUIManager.ResetUI();
    }



    public void GiveBuff(Buff buff, int input)
    {
        
        if (!buffs.ContainsKey(buff))
        {
            BuffAdd(buff);
            //HighLightBuff(buff); 
        }

        int beforeNumber = buffs[buff].Number;

        if (buffs[buff].GiveBuff(input) == 0)
        {
            Debug.Log("zero");
            buffs[buff].SetOff(structure);
            buffs.Remove(buff);
            UIBuffSetUp(buff, 0);
        }
        else
        {
            UIBuffSetUp(buff, buffs[buff].Number);
            if (beforeNumber != buffs[buff].Number)
            {
                HighLightBuff(buff);
            }
        }
    }

    public void SetBuff(Buff buff, int input)
    {
        if (!buffs.ContainsKey(buff))
        {
            BuffAdd(buff);
            //HighLightBuff(buff);
        }

        int beforeNumber = buffs[buff].Number;

        if (buffs[buff].SetBuff(input) == 0)
        {
            //Debug.Log("zero");
            buffs[buff].SetOff(structure);
            buffs.Remove(buff);
            UIBuffSetUp(buff, 0);
        }
        else
        {
            UIBuffSetUp(buff, buffs[buff].Number);
            if (beforeNumber != buffs[buff].Number)
            {
                HighLightBuff(buff);
            }
        }
    }

    public void HighLightBuff(Buff buff)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => buffUIManager.HighlightBuff(buff));
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() =>
        VFXObjectPool.Instance.VFXPull(BuffSprite.name, structure, structure, 0, 0.5f, BuffSprite.Impact, buff), 0.1f
        );
    }

    public List<TooltipContent> ReturnToolTips()
    {
        List<TooltipContent> contents = new List<TooltipContent> ();

        foreach (var buff in buffs)
        {
            contents.Add(buff.Value.ToolTip());
        }
        return contents;
    }

    public int BuffActNum(Buff buff, int input)
    {
        if (buffs.ContainsKey(buff))
        {
            return buffs[buff].Calculation(input);
        }
        else
        {
            return input;
        }
    }

    public int BuffNumber(Buff buff)
    {
        if (buffs.ContainsKey(buff))
        {
            return buffs[buff].Number;
        }
        else
        {
            return 0;
        }
    }

}

public class Buffs : ScriptableObject
{
    public EffectSO effect;

    public int BuffKey;

    public Buff thisBuff;
    public AbActive active;
    public Buff newBuff;

    public BuffDescription description;

    public Sprite sprite;

    public bool IsMinus = true;
    public bool isPossibleToMinus;

    protected Structure caster;

    public virtual Buff buff
    {
        get { return Buff.Weak; }
    }


    protected int number;
    public virtual int Number
    {
        get
        {
            return number;
        }
        set
        {

            number = value;
            
        }

    }
    protected int output;

    public int Calculation(int input)
    {
        return ActNum(input);
    }

    public virtual void Active(ref int input)
    {

    }
    protected virtual int ActNum(int input)
    {
        return input;
    }

    public virtual bool Minus()
    {
        if (Number > 0)
        {
            if (IsMinus)
            {
                Number--;
            }

            if (Number == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        return true;
    }

    public virtual int GiveBuff(int input)
    {
        Number += input;
        if (!isPossibleToMinus)
        {
            if (Number < 0)
            {
                Number = 0;
            }
        }
        return Number;
    }

    public virtual int SetBuff(int input)
    {
        Number = input;
        if (!isPossibleToMinus)
        {
            if (Number < 0)
            {
                Number = 0;
            }
        }
        return Number;
    }

    public void HighLightBuff()
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => caster.BuffManager.buffUIManager.HighlightBuff(buff));
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() =>
        VFXObjectPool.Instance.VFXPull(caster.BuffManager.BuffSprite.name, caster, caster, 0, 0.5f, caster.BuffManager.BuffSprite.Impact, buff), 0.1f
        );
    }

    public virtual void EffectActive(EffectSO effect, Structure target, Structure caster)
    {
        if (effect != null)
        {
            ActionQueueManager.Instance.EnqueueVoidActionAfter(() => effect.Excute(target, caster), effect.Time);
        }
    }

    public virtual void SetUp(Structure caster)
    {
        this.caster = caster;
    }
    public virtual void SetOff(Structure caster)
    {

    }

    public virtual TooltipContent ToolTip()
    {
        return description.TooltipReturn(Number, sprite);
    }

    public TooltipContent ToolTip(int input)
    {
        return description.TooltipReturn(input, sprite);
    }
}

