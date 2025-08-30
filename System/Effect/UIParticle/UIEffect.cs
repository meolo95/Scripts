using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class UIEffect : BasicEffect
{
    public RectTransform rect;

    Vector2 end;

    public float beforeTime;
    public float AddTime;

    public bool IsField;

    public int coefficientY;
    public int controlPoint = 4;

    public void AddSetup(Vector3 end)
    {
        this.end = end;

        Move();

    }

    public override IEnumerator Push(float time)
    {
        if (time == -1)
        {
            yield return null;
        }
        else
        {
            yield return new WaitForSeconds(time);
            yield return new WaitForSeconds(AddTime);
            if (!IsField)
            {
                UIEffectManager.Instance.Push(gameObject, name);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }

    Sequence sequence;

    public void Move()
    {
        sequence = DOTween.Sequence();

        Vector2 startPos = rect.position;

        Vector2 lineVector = end - startPos;

        // 중간 점 개수 설정 (더 많을수록 구부러짐 증가)
        int controlPointCount = controlPoint;

        // 경로를 저장할 리스트
        List<Vector3> path = new List<Vector3>();
        path.Add(startPos);

        float bias = coefficientY * 200f;

        // 랜덤 곡선 경로 추가
        for (int i = 1; i <= controlPointCount; i++)
        {
            // 진행 방향을 기준으로 랜덤 위치를 추가
            float t = (float)i / (controlPointCount + 1); // 비율
            Vector2 basePoint = Vector2.Lerp(startPos, end, t);

            // 수직 벡터를 기준으로 랜덤한 변형
            Vector2 perpendicularVector = new Vector2(-lineVector.y, lineVector.x).normalized;


            float randomOffset = Random.Range(-100f, 100f) + bias; // 랜덤 오프셋 크기


            Vector2 randomPoint = basePoint + perpendicularVector * randomOffset;

            path.Add(randomPoint);
        }

        // 마지막 점(목적지)
        path.Add(end);

        // DOTween Sequence 생성
        sequence.AppendInterval(beforeTime);

        // CatmullRom 경로로 설정 (더 부드럽게 연결)
        sequence.Append(rect.DOPath(path.ToArray(), time, PathType.CatmullRom));
    }


    public void MoveW()
    {
        sequence = DOTween.Sequence();

        // 시작점, 중간 곡선 제어점, 끝점 설정
        Vector2 startPos = rect.anchoredPosition;
        Vector2 middlePos = (startPos + end) / 2 + new Vector2(100, 50); // 곡선이 휘어지는 제어점
        Vector2 endPos = end;

        float duration = time;

        // 베지어 곡선 계산을 위한 코루틴
        sequence.Append(DOTween.To(() => 0f, t =>
        {
            // t값을 사용하여 베지어 곡선 계산
            Vector2 newPos = CalculateBezierPoint(t, startPos, middlePos, endPos);
            rect.anchoredPosition = newPos; // UI의 위치를 베지어 곡선상의 좌표로 업데이트

        }, 1f, duration).SetEase(Ease.Linear));
    }

    // 2차 베지어 곡선을 계산하는 함수
    private Vector2 CalculateBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2)
    {
        // 베지어 곡선 공식
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;

        Vector2 p = (uu * p0) + (2 * u * t * p1) + (tt * p2);
        return p;
    }
}
