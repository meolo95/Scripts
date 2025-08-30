using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileBounce : ProjectileParabola
{
    public int bounces;

    public override void Move(Structure Target, Structure caster)
    {
        Vector3 startPoint = caster.transform.position;
        Vector3 endPoint = Target.transform.position;


        float time = 2f; // 전체 경로를 따라 이동하는 시간

        List<Vector3> path = new List<Vector3>();
        path.Add(startPoint); // 시작점 추가

        for (int i = 1; i <= bounces; i++)
        {
            float t = (float)i / (bounces + 1);
            Vector3 bouncePoint = Vector3.Lerp(startPoint, endPoint, t);
            bouncePoint.y += Mathf.Sin(t * Mathf.PI) * maxHeight; // 포물선 효과를 주기 위해 Sin 함수를 사용
            path.Add(bouncePoint);
        }

        path.Add(endPoint); // 끝점 추가

        

        // DOTween을 사용하여 경로를 따라 이동
        transform.DOPath(path.ToArray(), time, PathType.CatmullRom).SetEase(type);
    }
}
