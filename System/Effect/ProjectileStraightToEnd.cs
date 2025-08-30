using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileStraightToEnd : Projectile
{
    public Ease type;
    public Ease Second;
    public DG.Tweening.Sequence sequence;
    public override void Move(Structure Target, Structure caster)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        sequence = DOTween.Sequence();

        Vector3 startPoint = caster.transform.position;
        Vector3 endPoint = Target.transform.position + Vector3.up * Random.Range(-1f, 1f);

        Vector3 direction = endPoint - startPoint;

        // 추가 이동한 점 계산
        Vector3 extendedEndPoint = endPoint + direction * 10;

        Vector3 newPos = endPoint - startPoint;
        float rotZ = Mathf.Atan2(newPos.y, newPos.x) * Mathf.Rad2Deg;

        sequence.Join(transform.DORotateQuaternion(Quaternion.Euler(0, 0, rotZ), 0f));

        sequence.Append(transform.DOMove(endPoint, time).SetEase(type));
        sequence.Append(transform.DOMove(extendedEndPoint, time * 10f).SetEase(Second));
    }
}
