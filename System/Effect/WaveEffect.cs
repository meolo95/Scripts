using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveEffect : Projectile
{

    public Ease type;

    public AnimationCurve NewEase;

    public bool UsingCustomEase;

    public Vector3 startPos;
    public Vector3 endPos;


    public override IEnumerator Push(float time)
    {
        if (time == -1)
        {
            yield return null;
        }
        else
        {
            yield return new WaitForSeconds(time);
            if (IsTrail)
            {
                ProjectileSetOff();
            }
            yield return new WaitForSeconds(AfterImpactTime);
            VFXObjectPool.Instance.Push(gameObject, name);
        }
    }

    public Vector3 DirectionCheck(Vector3 vector)
    {
        if (!caster.isEnemy)
        {
            vector.x = vector.x * 1;
        }
        else
        {
            vector.x = vector.x * -1;
        }
        return vector;
    }

    public void XDirection()
    {
        if (caster.structureType != StructureType.Enemy)
        {
            Vector3 currentScale = transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            transform.localScale = new Vector3(x, currentScale.y, currentScale.z);
        }
        else
        {
            Vector3 currentScale = transform.localScale;
            float x = currentScale.x;
            x = Mathf.Abs(x);
            transform.localScale = new Vector3(-x, currentScale.y, currentScale.z);
        }
    }


    public override void Move(Structure Target, Structure caster)
    {

        XDirection();

        Vector3 startPoint = DirectionCheck(startPos);
        Vector3 endPoint = DirectionCheck(endPos);

        transform.position = startPoint;

        //transform.DORotateQuaternion(Quaternion.Euler(0, 0, rotZ), 0f);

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
