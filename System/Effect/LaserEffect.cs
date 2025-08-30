using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class LaserEffect : BasicEffect
{
    Structure target;

    public Vector3[] laserStart;

    Vector3 startPoint;

    public GameObject LaserObject;
    public GameObject targetObject;

    public float delay;
    public float AfterDelay;
    public float AfterTime;

    public AnimationCurve NewEase;
    public Ease easeType;
    public bool UsingCustomEase;

    bool IsEnemy;
    float n;

    public float startmultiflier = 10f;
    public float targetmultiflier = 10f;


    public virtual void SetUp(string name, float time, Structure target, Vector3 startPoint, bool IsEnemy, float multiflier = 10f)
    {
        this.name = name;
        this.time = time;
        this.target = target;

        float x = startPoint.x;
        if (IsEnemy)
        {
            Debug.Log("ItsEnemy02");
            startPoint.x = x;
            Debug.Log(startPoint);
            //x = Mathf.Abs(x) * 1;
        }
        else
        {
            startPoint.x = -x;
            //x = Mathf.Abs(x) * -1;
        }

        this.startPoint = startPoint;
        Debug.Log(startPoint);
        n = multiflier;
        this.IsEnemy = IsEnemy;
        //LaserObject.SetActive(true);
        StartMove(target);
        BeforeMove();
        LaserObject.SetActive(true);
        Move(target);
    }


    public override IEnumerator Push(float time)
    {
        if (time == -1)
        {
            yield return null;
        }
        else
        {
            yield return new WaitForSeconds(delay);
            //LaserObject.SetActive(true);
            yield return new WaitForSeconds(time);
            //LaserObject.SetActive(false);
            yield return new WaitForSeconds(AfterDelay);
            LaserObject.SetActive(false);
            yield return new WaitForSeconds(AfterTime);
            VFXObjectPool.Instance.Push(gameObject, name);
        }
    }

    public void BeforeMove()
    {
        Vector3 point = laserStart[Utils.GetRandomIndex(0, laserStart.Length)];
        float x = point.x;
        if (IsEnemy)
        {
            x = Mathf.Abs(x) * -1;
        }
        else
        {
            x = Mathf.Abs(x) * 1;
        }
        point.x = x;
        transform.position = point;
    }

    public virtual void StartMove(Structure Target)
    {
        Vector3 StartPos = Target.transform.position + startPoint;
        Vector3 direction = (Target.transform.position - StartPos).normalized;

        //direction = Vector3.zero;


        targetObject.transform.position = StartPos - direction * n;
    }


    public virtual void Move(Structure Target)
    {
        Vector3 StartPos = Target.transform.position + startPoint;

        Vector3 direction = (Target.transform.position - StartPos).normalized;

        //direction = Vector3.zero;


        targetObject.transform.position = StartPos - direction * startmultiflier;

        Sequence sequence = DOTween.Sequence();

        sequence.AppendInterval(delay);
        Vector3 endPoint = Target.transform.position + direction * targetmultiflier;
        //Vector3 endPoint = Target.transform.position;

        if (UsingCustomEase)
        {
            sequence.Append(targetObject.transform.DOMove(endPoint, time).SetEase(NewEase));
        }
        else
        {
            sequence.Append(targetObject.transform.DOMove(endPoint, time).SetEase(easeType));
        }


    }
}
