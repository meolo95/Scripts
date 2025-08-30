using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class NumberAnimation : MonoBehaviour
{
    public TextMeshProUGUI numberText;

    private void Awake()
    {
        numberText = GetComponent<TextMeshProUGUI>();
    }

    Sequence sequence;

    public void Set(float endValue)
    {

        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }

        sequence = DOTween.Sequence();

        float startValue = float.Parse(numberText.text);

        // 시작값에서 끝값까지 애니메이션
        sequence.Append(
        DOTween.To(() => startValue, x =>
        {
            startValue = x;
            numberText.text = Mathf.FloorToInt(startValue).ToString(); // 소수점 없이 정수만 표시
        }, endValue, 0.5f));
    }
}