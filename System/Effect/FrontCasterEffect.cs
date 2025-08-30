using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrontCasterEffect : Projectile
{
    public Ease type;

    public AnimationCurve NewEase;

    public bool UsingCustomEase;

    public float distance;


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

    public Vector3 DirectionCheck()
    {
        if (caster.isEnemy)
        {
            return Vector3.left;
        }
        else
        {
            return Vector3.right;
        }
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
        Vector3 endPoint = transform.position + DirectionCheck() * distance;
        Debug.Log("Move1");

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
