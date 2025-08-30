using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PartsEffect : BasicEffect
{
    public GameObject[] parts;
    public float activeDelay;


    public override void SetUp(string name, float time)
    {
        this.name = name;
        this.time = time;

        PartsSetOff();
        Move();
    }

    public void PartsSetOff()
    {
        foreach (var part in parts)
        {
            part.SetActive(false);
        }
    }


    Sequence sequence;

    public void Move()
    {
        sequence = DOTween.Sequence();



        foreach (var part in parts)
        {
            sequence.AppendCallback(() => part.SetActive(true));
            sequence.AppendInterval(activeDelay);
        }
    }

}
