using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ChargingProjectile : Projectile
{


    public Ease type;
    public float delay;
    public AnimationCurve NewEase;

    public bool UsingCustomEase;

    Sequence sequence;
    public override void Move(Structure Target, Structure caster)
    {
        //float before = time * delay;

        sequence = DOTween.Sequence();

        sequence.AppendInterval(delay);
        Vector3 startPoint = caster.transform.position;
        Vector3 endPoint = Target.transform.position;

        // 포물선 경로의 중간 제어점을 계산
        Vector3 controlPoint1 = startPoint + (endPoint - startPoint) / 3 + Vector3.up * maxHeight;
        Vector3 controlPoint2 = startPoint + (endPoint - startPoint) * 2 / 3 + Vector3.up * maxHeight;

        // 경로 정의
        Vector3[] path = new Vector3[] { startPoint, controlPoint1, controlPoint2, endPoint };

        // DOTween을 사용하여 경로를 따라 이동
        if (UsingCustomEase)
        {
            sequence.Append(transform.DOPath(path, time - delay, PathType.CatmullRom).SetEase(NewEase));
        }
        else
        {
            sequence.Append(transform.DOPath(path, time - delay, PathType.CatmullRom).SetEase(type));
        }
    }


   
}
