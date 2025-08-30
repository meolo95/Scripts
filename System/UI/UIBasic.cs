using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;

public class UIBasic : MonoBehaviour
{

    public RectTransform rectTransform;
    public CanvasGroup canvas;
    public DG.Tweening.Sequence mySequence;
    public Vector2 origin;

    public bool IsOn = false;

    bool Setted;
    private void Awake()
    {
        Vector2 temp = rectTransform.anchoredPosition;
        origin = temp;
        Setted = true;
    }

    public void SetUp()
    {
        if (!Setted)
        {
            Vector2 temp = rectTransform.anchoredPosition;
            origin = temp;
            Setted = true;
        }
    }

    public void SetInteractive(bool check, bool blockCheck)
    {
        canvas.interactable = check;
        canvas.blocksRaycasts = blockCheck;
    }

    public virtual void Open(float posX, float posY, float time, Ease ease = Ease.OutCirc, bool fade = true)
    {
        SetUp();
        if (!IsOn)
        {
            if (mySequence != null)
            {
                if (mySequence.IsPlaying())
                {
                    mySequence.Kill();
                }
            }
            mySequence = DOTween.Sequence();
            IsOn = true;

            if (fade)
            {
                FirstFade(canvas, 0f);
                gameObject.SetActive(true);
            }
            mySequence.AppendCallback(() => SetInteractive(false, true));
            mySequence.Append(rectTransform.DOAnchorPos(new Vector2(origin.x + posX, origin.y + posY), 0f));
            mySequence.Append(rectTransform.DOAnchorPos(origin, time).SetEase(ease));
            if (fade)
            {
                //Fade(canvas, 1f, time);
                mySequence.Join(canvas.DOFade(1f, time));
            }
            mySequence.AppendCallback(() => SetInteractive(true, true));
        }
    }


    public void OpenScale(float startx, float starty, float sclX, float sclY, float time, Ease ease = Ease.OutCirc, bool fade = true)
    {
        SetUp();
        if (!IsOn)
        {
            if (mySequence != null)
            {
                if (mySequence.IsPlaying())
                {
                    mySequence.Kill();
                }
            }
            mySequence = DOTween.Sequence();
            IsOn = true;

            if (fade)
            {
                FirstFade(canvas, 0f);
                gameObject.SetActive(true);
            }
            mySequence.AppendCallback(() => SetInteractive(false, true));
            //mySequence.Append(rectTransform.DOAnchorPos(new Vector2(origin.x + posX, origin.y + posY), 0f));
            mySequence.Append(rectTransform.DOScaleX(startx, 0f).SetEase(ease));
            mySequence.Join(rectTransform.DOScaleY(starty, 0f).SetEase(ease));


            mySequence.Append(rectTransform.DOScaleX(sclX, time).SetEase(ease));
            mySequence.Join(rectTransform.DOScaleY(sclY, time).SetEase(ease));
            //mySequence.Append(rectTransform.DOAnchorPos(origin, time).SetEase(ease));
            if (fade)
            {
                //Fade(canvas, 1f, time);
                mySequence.Join(canvas.DOFade(1f, time));
            }
            mySequence.AppendCallback(() => SetInteractive(true, true));
        }
    }
    public void CloseScale(float sclX, float sclY, float time, bool fade = true)
    {
        SetUp();
        if (IsOn)
        {
            if (mySequence != null)
            {
                if (mySequence.IsPlaying())
                {
                    mySequence.Kill();
                }
            }
            IsOn = false;
            if (fade)
            {
                FirstFade(canvas, 1f);
            }
            mySequence = DOTween.Sequence();
            mySequence.AppendCallback(() => SetInteractive(false, false));
            //mySequence.Append(rectTransform.DOAnchorPos(origin, 0f));
            //mySequence.Append(rectTransform.DOAnchorPos(new Vector2(origin.x + posX, origin.y + posY), time));
            mySequence.Append(rectTransform.DOScaleX(sclX, time));
            mySequence.Join(rectTransform.DOScaleY(sclY, time));
            if (fade)
            {
                Fade(canvas, 0f, time);
                mySequence.Append(rectTransform.DOScaleX(1f, 0f));
                mySequence.Append(rectTransform.DOScaleY(1f, 0f));
                mySequence.OnComplete(() => gameObject.SetActive(false));
            }
        }
    }


    public virtual void Move(float posX, float posY, float time)
    {
        if (mySequence != null)
        {
            if (mySequence.IsPlaying())
            {
                mySequence.Kill();
            }
        }
        //origin = rectTransform;
        mySequence = DOTween.Sequence();
        mySequence.AppendCallback(() => SetInteractive(false, true));
        mySequence.Append(rectTransform.DOAnchorPos(new Vector2(posX, posY), time));
        mySequence.AppendCallback(() => SetInteractive(true, true));
    }


    public virtual void Close(float time)
    {
        if (IsOn)
        {
            if (mySequence != null)
            {
                if (mySequence.IsPlaying())
                {
                    mySequence.Kill();
                }
            }
            mySequence = DOTween.Sequence();


            mySequence.AppendCallback(() => SetInteractive(false, false));
            mySequence.AppendCallback(() => Fade(canvas, 0f, time));
            mySequence.AppendInterval(time);
            IsOn = false;
            gameObject.SetActive(false);
        }
    }

    public virtual void Close(float posX, float posY, float time, bool fade = true)
    {
        SetUp();
        if (IsOn)
        {
            if (mySequence != null)
            {
                if (mySequence.IsPlaying())
                {
                    mySequence.Kill();
                }
            }
            IsOn = false;
            if (fade)
            {
                FirstFade(canvas, 1f);
            }
            mySequence = DOTween.Sequence();
            mySequence.AppendCallback(() => SetInteractive(false, false));
            mySequence.Append(rectTransform.DOAnchorPos(origin, 0f));
            mySequence.Append(rectTransform.DOAnchorPos(new Vector2(origin.x + posX, origin.y + posY), time));
            if (fade)
            {
                Fade(canvas, 0f, time);
                mySequence.OnComplete(() => gameObject.SetActive(false));
            }
        }

    }

    public void OpenThenClose(float posX, float posY, float openTime, float lifeTime, Ease ease = Ease.OutCirc, bool fade = true)
    {
        SetUp();

        if (!IsOn)
        {
            if (mySequence != null && mySequence.IsPlaying())
            {
                mySequence.Kill();
            }

            mySequence = DOTween.Sequence();
            IsOn = true;

            if (fade)
            {
                FirstFade(canvas, 0f);
                gameObject.SetActive(true);
            }

            mySequence.AppendCallback(() => SetInteractive(false, true));
            mySequence.Append(rectTransform.DOAnchorPos(new Vector2(origin.x + posX, origin.y + posY), 0f));
            mySequence.Append(rectTransform.DOAnchorPos(origin, openTime).SetEase(ease));

            if (fade)
            {
                mySequence.Join(canvas.DOFade(1f, openTime));
            }

            mySequence.AppendCallback(() => SetInteractive(true, true));

            // 딜레이 후 자동 Close
            mySequence.AppendInterval(lifeTime);
            mySequence.AppendCallback(() =>
            {
                Close(posX, posY, openTime); // 혹은 원하는 close 애니메이션 시간
            });
        }
    }
    public bool CheckOpenClose(float posX, float posY, float time, Ease ease = Ease.OutCirc, bool fade = true)
    {
        SetUp();
        if (IsOn)
        {
            Close(posX, posY, time, fade);
            return false;
        }
        else
        {
            Open(posX, posY, time, ease, fade);
            return true;
        }
    }

    public void FirstFade(CanvasGroup canvas, float endValue)
    {
        canvas.alpha = endValue;
    }

    public virtual void Fade(CanvasGroup canvas, float endValue, float duration = 0f)
    {
        canvas.DOFade(endValue, duration);

    }

    public virtual void FadeOnOff(float endValue, bool check, float duration = 0f)
    {
        IsOn = check;
        if (check)
        {
            gameObject.SetActive(check);
        }
        mySequence = DOTween.Sequence();
        mySequence.Append(canvas.DOFade(endValue, duration));
        if (!check)
        {
            mySequence.OnComplete(() => gameObject.SetActive(false));
        }
    }

}
