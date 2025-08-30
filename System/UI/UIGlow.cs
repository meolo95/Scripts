using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using PolyAndCode.UI.effect;
using UnityEngine.EventSystems;
using DG.Tweening;

public class UIGlow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI text;
    [SerializeField] private CurrentPanel currentPanel;
    protected UIGradient uiGradient;
    public Gradient gradient;

    protected bool IsOn;

    protected Sequence sequence;

    protected GradientAlphaKey[] alphaKeys;
    protected GradientColorKey[] colorKeys;


    private void Awake()
    {
        uiGradient = gameObject.GetComponent<UIGradient>();
        alphaKeys = gradient.alphaKeys;
        colorKeys = gradient.colorKeys;

        //uIGradient.gradient = gradient;
        SetGradientAlpha(0f, 0f, 0f, new Vector2(0f, -0.5f));
    }
    private void Start()
    {
        //MenuUIManager.Instance.MenuClick += () => SetTextOnOff();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!IsOn)
        {
            SetGradientAlpha(0.5f, 0f, 0.3f, new Vector2(0f, -0.5f));
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!IsOn)
        {
            SetGradientAlpha(0f, 0f, 0.3f, new Vector2(0f, -0.5f));
        }
    }


    public virtual void SetTextOnOff()
    {
    }

    public void Choice(bool check)
    {
        SetTextOnOff(check);
    }


    public void SetTextOnOff(bool check)
    {
        if (check)
        {
            text.color = Color.white;
            IsOn = true;
            SetGradientAlpha(1f, 0f, 0.3f, new Vector2(0f, -0.5f));
            //Debug.Log("White");
        }
        else
        {
            text.color = Color.gray;
            IsOn = false;
            SetGradientAlpha(0f, 0f, 0.3f, new Vector2(0f, -0.5f));
            //Debug.Log("Gray");
        }
    }


    public void SetGradientAlpha(float Falpha, float Balpha, float duration, Vector2 offSet)
    {

        float startAlphaZero = alphaKeys[0].alpha;
        Vector2 startOffset = uiGradient.offset;


        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        sequence = DOTween.Sequence();

        Tween tweenAlphaZero = DOTween.To(() => startAlphaZero, x =>
        {
            alphaKeys[0].alpha = x;
            UpdateGradient();
        }, Falpha, duration).SetEase(Ease.Linear);

        Tween tweenOffset = DOTween.To(() => startOffset, x =>
        {
            //uiGradient.offset = x;
        }, offSet, duration).SetEase(Ease.Linear);

        sequence.Join(tweenAlphaZero);
        //sequence.Join(tweenOffset);
        
    }

    public void UpdateGradient()
    {
        gradient.SetKeys(colorKeys, alphaKeys);
        uiGradient.gradient = gradient;
    }

}
