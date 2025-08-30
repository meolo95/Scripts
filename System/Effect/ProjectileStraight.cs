using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileStraight : Projectile
{
    public Ease type;

    public AnimationCurve NewEase;

    public bool UsingCustomEase;

    public override void Move(Structure Target, Structure caster)
    {
        Vector3 currentScale = transform.localScale;
        float x = currentScale.x;
        x = Mathf.Abs(x);
        transform.localScale = new Vector3(x, currentScale.y, currentScale.z);


        Vector3 startPoint = caster.transform.position;
        Vector3 endPoint = Target.transform.position + Vector3.up * Random.Range(-0.4f, 0.4f);

        Vector3 newPos = endPoint - startPoint;
        float rotZ = Mathf.Atan2(newPos.y, newPos.x) * Mathf.Rad2Deg;

        transform.DORotateQuaternion(Quaternion.Euler(0, 0, rotZ), 0f);

        if (UsingCustomEase)
        {
            transform.DOMove(endPoint, time).SetEase(NewEase);
        }
        else
        {
            transform.DOMove(endPoint, time).SetEase(type);
        }
    }
}
