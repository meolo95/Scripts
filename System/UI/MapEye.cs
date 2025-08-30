using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapEye : MonoBehaviour
{
    public RectTransform pupil;
    public float radius = 10f;
    public float moveTime = 1f;
    public float delayBetweenMoves = 0.5f;

    [Tooltip("경향성 방향 (예: 위쪽은 (0,1), 오른쪽은 (1,0))")]
    public Vector2 biasDirection = Vector2.up;
    [Range(0f, 1f)]
    public float biasStrength = 0.7f; // 0 = 완전 무작위, 1 = 완전 편향

    private Tween moveTween;


    private void OnEnable()
    {
        MoveWithBias();
    }

    void MoveWithBias()
    {
        Vector2 random = Random.insideUnitCircle.normalized;
        Vector2 biased = (random * (1f - biasStrength) + biasDirection.normalized * biasStrength).normalized;
        Vector2 target = biased * Random.Range(0f, radius);

        moveTween = pupil.DOAnchorPos(target, moveTime)
            .SetEase(Ease.InOutSine)
            .OnComplete(() => DOVirtual.DelayedCall(delayBetweenMoves, MoveWithBias));
    }

    void OnDisable()
    {
        moveTween?.Kill();
    }
}
