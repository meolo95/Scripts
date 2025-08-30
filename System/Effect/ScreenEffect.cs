using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[System.Serializable]
public class ScreenEffect
{
    public Image[] screens;

    Sequence sequence;

    public void SetAlpha(float input, float time, int screenNumber = 0)
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        sequence = DOTween.Sequence();
        Color currentColor = screens[screenNumber].color;
        sequence.Append(DOTween.To(() => currentColor.a, x => {
            currentColor.a = x;
            screens[screenNumber].color = currentColor;  // 알파값을 적용
        }, input, time/3));

        sequence.Append(DOTween.To(() => currentColor.a, x => {
             currentColor.a = x;
            screens[screenNumber].color = currentColor;  // 알파값을 적용
         }, 0, time));
    }
}
