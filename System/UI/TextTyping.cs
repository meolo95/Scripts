using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;

public class TextTyping : MonoBehaviour
{
    public TextMeshProUGUI textComponent;

    string text;

    Sequence sequence;

    private float baseCharDelay = 0.03f;



    public void Setup(string fullText)
    {
        textComponent = gameObject.GetComponent<TextMeshProUGUI>();
        textComponent.text = "";
        text = fullText;
    }

    public void Typing(float delay)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        sequence = DOTween.Sequence();

        textComponent.text = ""; // 초기화
        textComponent.maxVisibleCharacters = 0; // 표시할 문자 초기화

        textComponent.text = text;

        float time = TextLengthTime(text);



        sequence.AppendInterval(delay);

        for (int i = 1; i <= text.Length; i++)
        {
            int visibleCharacters = i; // 현재 보이는 글자 수
            sequence.AppendInterval(time) // 글자당 일정한 시간
                    .AppendCallback(() => textComponent.maxVisibleCharacters = visibleCharacters);
        }


    }


    private float skipTimeScale = 2.5f;
    public void ShowAll()
    {
        // 재생 중인 타이핑 시퀀스가 있으면 중단
        if (sequence != null && sequence.IsPlaying())
        {
            //sequence.Kill();  // 남은 콜백 제거
            //textComponent.maxVisibleCharacters = text.Length;

            sequence.timeScale = skipTimeScale;
        }
    }


    float TextLengthTime(string txt)
    {
        const float baseDelay = 0.025f;   // 기본 글자당 지연
        const float lengthThr = 400f;    // 이 길이일 때 baseDelay의 절반이 됨
        const float minDelay = 0.005f;  // 최소 지연시간 하한

        float factor = 1f + (txt.Length / lengthThr);
        float result = baseDelay / factor;
        return Mathf.Max(minDelay, result);
    }


    public void Erase()
    {
        textComponent.text = "";
    }


    public void Making(string fullText)
    {
        textComponent.text = ""; // 초기화
        textComponent.maxVisibleCharacters = 0; // 표시할 문자 초기화

        textComponent.text = fullText;

    }



}
