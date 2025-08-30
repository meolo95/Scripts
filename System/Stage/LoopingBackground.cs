using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LoopingBackground : MonoBehaviour
{

    [SerializeField] private Transform bg1;
    [SerializeField] private Transform bg2;
    [SerializeField] private float scrollTime = 30f;

    private Sequence seq;


    private void OnEnable()
    {
        StartScrolling();
    }

    private void OnDisable()
    {
        if (seq != null && seq.IsActive())
            seq.Kill();
    }

    private void StartScrolling()
    {
        // 항상 이어붙이기
        bg1.localPosition = Vector3.zero;
        bg2.localPosition = new Vector3(-11.57266f, 0, 0);

        seq = DOTween.Sequence().SetLoops(-1, LoopType.Restart);

        seq.Append(bg1.DOLocalMoveX(11.57266f, scrollTime).SetEase(Ease.Linear));
        seq.Join(bg2.DOLocalMoveX(0, scrollTime).SetEase(Ease.Linear));

        seq.AppendCallback(() =>
        {
            // bg1을 오른쪽 끝으로 재배치
            bg1.localPosition = new Vector3(-11.57266f, 0, 0);
            // swap
            var temp = bg1;
            bg1 = bg2;
            bg2 = temp;
        });
    }

}