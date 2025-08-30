using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EffectByBuff : EffectByDOTween
{

    private void Awake()
    {
        originScl = transform.localScale;
    }


    public void SetUp(string name, float time, Structure target, Structure caster, EffectSO Impact, Buff buff)
    {
        this.name = name;
        this.time = time;
        this.Impact = Impact;
        this.target = target;
        this.caster = caster;
        this.sprite.sprite = BuffListManager.Instance.BuffSprite(buff);
        if (IsByPos)
        {
            OpenAndClose(position.x, position.y, time);
        }
        else
        {
            OpenAndCloseScale(scale.x, scale.y, time);
        }
        //Move(target, caster);
    }

    public void SetUp(string name, float time, Structure target, Structure caster, Sprite sprite)
    {
        this.name = name;
        this.time = time;
        this.target = target;
        this.caster = caster;
        this.sprite.sprite = sprite;
        if (IsByPos)
        {
            OpenAndClose(position.x, position.y, time);
        }
        else
        {
            OpenAndCloseScale(scale.x, scale.y, time);
        }
        //Move(target, caster);
    }


    public override void OnEnable()
    {
        base.OnEnable();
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
            if (Impact != null)
            {
                Impact.Excute(target, caster);
            }
            yield return new WaitForSeconds(time);
            VFXObjectPool.Instance.Push(gameObject, name);
        }
    }

    public void OpenAndClose(float x, float y, float time)
    {
        mySequence = DOTween.Sequence();
        origin = target.transform.localPosition;
        Fade(0f, 0f);

        Fade(1f, time);

        mySequence.Append(trans.DOMove(new Vector3(origin.x + x, origin.y + y, origin.z), 0f));
        mySequence.Append(trans.DOMove(origin, time));

        mySequence.OnComplete(() => Fade(0f, time));
    }

    public void OpenAndCloseScale(float x, float y, float time)
    {
        mySequence = DOTween.Sequence();
        origin = target.transform.localPosition;
        Fade(0.8f, 0f);
        mySequence.Append(trans.DOMove(origin, 0f));
        mySequence.Append(trans.DOScale(originScl, 0f));
        mySequence.Append(trans.DOScale(new Vector3(originScl.x + x, originScl.y + y, originScl.z), time));

        mySequence.OnComplete(() => Fade(0f, time));
    }

    public void Fade(float endValue, float time)
    {
        sprite.DOFade(endValue, time);
    }

}
