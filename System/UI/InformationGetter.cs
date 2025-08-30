using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IClickHandler
{

    public bool HandleClick(EnemyProperty enemy)
    {
        return true;
    }
    public bool HandleClick(Relics relic)
    {
        return true;
    }
    public bool HandleClick(Property card)
    {
        return true;
    }

    public bool HandleClickUI(Relics relic, RelicInvenUI caller)
    {
        return true;
    }

}


public class InformationGetter : MonoBehaviour
{
    public static InformationGetter Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


}
