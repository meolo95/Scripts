using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class HitNumber : MonoBehaviour
{
    public TextMeshPro number;
    public Color minusC;
    public Color plusC;
    public Color plusHC;

    bool plus;
    public void SetUp(int input, bool IsGreen = false)
    {
        if (input > 0)
        {
            if (IsGreen)
            {
                number.text = "+" + input.ToString();
                plus = true;
                number.color = plusHC;
            }
            else
            {
                number.text = "+" + input.ToString();
                plus = true;
                number.color = plusC;
            }
        }
        else
        {
            number.text = input.ToString();
            plus = false;
            number.color = minusC;
        }
        Move(plus);
        StartCoroutine(Wait());
    }

    public void SetUp(string input)
    {
        number.text = input;
        plus = true;
        number.color = plusC;
        Move(plus);
        StartCoroutine(Wait());
    }

    private void OnEnable()
    {
        //number.color = Color.white;
        //Move(plus);
        //StartCoroutine(Wait());
    }


    public void Move(bool plus)
    {
        transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f);
        if (plus)
        {
            transform.DOMove(transform.position + (Vector3.up * 0.5f), 2.5f);
            number.DOFade(0f, 2.5f);
        }
        else
        {
            Vector3 startPosition = transform.position;

            Sequence sequence = DOTween.Sequence();
            Vector3 nextPos = startPosition + Utils.RandomPos(1.5f, 0f, 0) + Vector3.up * 0.5f;
            transform.DOMove(nextPos, 2.5f);
            // 애니메이션 추가: 위로 뛰어오르기
            //transform.DOJump(nextPos, 6f, 1, 2.5f)
            //.SetEase(Ease.InCirc);
            number.DOFade(0f, 2.5f);
        }
        //number.DOFade(0f, 1f);
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1.5f);
        ObjectPool.Instance.Push(gameObject, "DemageNumber");
    }
}
