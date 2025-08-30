using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GlobalEventManager : MonoBehaviour
{
    public static GlobalEventManager Instance;


    public event Action LanguageChanged;


    public event Action BattleStart;
    public event Action<Structure, CardStructure> Attack;
    public event Action MyTurnStart;
    public event Action MyTurnEnd;
    public event Action AlliesTurnStart;
    public event Action AlliesTurnEnd;
    public event Action EnemyTurnStart;
    public event Action EnemyTurnEnd;
    public event Action<Property> Play;
    public event Action<Property> Draw;
    public event Action BattleEnd;
    public event Action<Structure> AnyoneDie;
    public event Action CardExtinct;
    public event Action<Property> CardAbandon;
    public event Action HideOrTaunt;
    public event Action<LineCell, LineCell, Structure> Move;
    public event Action<Property> CardCreate;

    public event Action<Structure, Structure> AnyoneKill;
    public event Action<Structure, Structure> AnyoneHit;

    public event Action HeroSkillUse;

    public void OnLanguageChanged()
    {
        LanguageChanged?.Invoke();
    }
    


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    


    public void OnBattleStart()
    {
        BattleStart?.Invoke();
    }
    public void OnAttack(Structure target, CardStructure card)
    {
        Attack?.Invoke(target, card);
    }
    public void OnEnemyTurnStart() 
    { 
        EnemyTurnStart?.Invoke();
        EnemyManager.Instance.IfBattleEnd();
    }
    public void OnEnemyTurnEnd()
    {
        EnemyTurnEnd?.Invoke();
        EnemyManager.Instance.IfBattleEnd();
    }
    public void OnMyTurnStart()
    {
         MyTurnStart?.Invoke();
        EnemyManager.Instance.IfBattleEnd();
    }
    public void OnMyTurnEnd()
    {
        MyTurnEnd?.Invoke();
        EnemyManager.Instance.IfBattleEnd();
    }
    public void OnAlliesTurnStart()
    {
        AlliesTurnStart?.Invoke();
        EnemyManager.Instance.IfBattleEnd();
    }
    public void OnAlliesTurnEnd()
    {
        AlliesTurnEnd?.Invoke();
        EnemyManager.Instance.IfBattleEnd();
    }
    public void OnPlay(Property property)
    {
        Play?.Invoke(property);
    }
    public void OnDraw(Property property)
    {
        Draw?.Invoke(property);
    }
    public void OnBattleEnd()
    {
        CardManager.Instance.BattleEndCards();
        TurnManager.Instance.BattleEndTurn();
        PlayerManager.Instance.BattleEnd();
        BattleEnd?.Invoke();
    }
    public void OnAnyoneDie(Structure target)
    {
        StageManager.Instance.recorder.killCount++;
        AnyoneDie?.Invoke(target);
    }
    public void OnCardExtinct()
    {
        CardExtinct?.Invoke();
    }


    public void OnCardAbandon(Property card)
    {
        CardAbandon?.Invoke(card);
    }


    public void OnHideOrTaunt()
    {
        HideOrTaunt?.Invoke();
    }

    public void OnMove(LineCell before, LineCell after, Structure mover)
    {
        Move?.Invoke(before, after, mover);
    }

    public void OnCardCreate(Property card)
    {
        Debug.Log("CardCreate");
        CardCreate?.Invoke(card);
        
    }

    public void OnAnyoneKill(Structure target, Structure killer)
    {
        AnyoneKill?.Invoke(target, killer);
    }

    public void OnAnyoneHit(Structure target, Structure hitter)
    {
        AnyoneHit?.Invoke(target, hitter);
    }

    public void OnHeroSkillUse()
    {
        HeroSkillUse?.Invoke();
    }
}
