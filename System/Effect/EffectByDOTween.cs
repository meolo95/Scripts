using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EffectByDOTween : Projectile
{
    public DG.Tweening.Sequence mySequence;
    public SpriteRenderer sprite;
    public Transform trans;
    protected Vector3 origin;
    protected Vector3 originScl;

    public bool IsByPos;

    public Vector2 scale;
    public Vector2 position;

    private void Awake()
    {
        originScl = transform.localScale;
    }

    public override void SetUp(string name, float time, Structure target, Structure caster, EffectSO Impact)
    {
        this.name = name;
        this.time = time;
        this.Impact = Impact;
        this.target = target;
        this.caster = caster;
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
            Impact.Excute(target, caster);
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
        Fade(0f, 0f);

        Fade(1f, time);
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
