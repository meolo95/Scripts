using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Instantiater : MonoBehaviour
{
    public static Instantiater Instance;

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

    public Buffs BuffInstantiate(Buffs buff)
    {
        Buffs clone = Instantiate(buff);
        return clone;
    }

    public Property CardInstantiate(Property card)
    {
        Property clone = Instantiate(card);
        return clone;
    }



}
