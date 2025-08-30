using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileFromOther : Projectile
{
    public float x;
    public float y;
    public Ease type;

    public override void Move(Structure Target, Structure caster)
    {
        //Vector3 startPoint = caster.transform.position;
        Vector3 endPoint = Target.transform.position;
        Vector3 startPoint;
        if (target.structureType == StructureType.Enemy)
        {
            startPoint = new Vector3(endPoint.x - x, endPoint.y + y, endPoint.z);
        }
        else
        {
            startPoint = new Vector3(endPoint.x + x, endPoint.y + y, endPoint.z);
        }
        

        Vector3 newPos = endPoint - startPoint;
        float rotZ = Mathf.Atan2(newPos.y, newPos.x) * Mathf.Rad2Deg;
        //transform.position = startPoint;
        transform.position = startPoint;
        transform.DOMove(startPoint, 0f).SetEase(type);

        transform.DORotateQuaternion(Quaternion.Euler(0, 0, rotZ), 0f);

        transform.DOMove(endPoint, time).SetEase(type);
    }
}
