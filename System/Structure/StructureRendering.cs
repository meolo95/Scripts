using DamageNumbersPro;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Rendering;

[System.Serializable]
public class StructureRendering
{
    public SortingGroup group;
    public Canvas canvas;
    public SpriteRenderer[] renders;
    public Transform trs;
    Sequence sequence;

    public GameObject Outline;

    public GameObject hideEffect;
    public GameObject TauntFrame;


    public GameObject TauntLine;

    public GameObject stigmaEffect;
    public GameObject blurEffect;
    public GameObject sleepEffect;

    bool isTaunt;
    bool isHide;
    bool isStigma;
    bool isBlur;
    bool isSleep;


    public void TauntLineSet(bool check)
    {
        TauntLine.SetActive(check);
    }

    public void SetSleep(bool check)
    {
        if (check)
        {
            if (!isSleep)
            {
                //ActionQueueManager.Instance.EnqueueVoidAction(() => VFXObjectPool.Instance.VFXPull("StigmaOnEffect", trs.position, 0, 5f));
                isSleep = true;
            }
        }
        else
        {
            isSleep = false;
        }
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => sleepEffect.SetActive(check), 0.1f);
    }
    public void SetBlur(bool check)
    {
        if (check)
        {
            if (!isBlur)
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() => VFXObjectPool.Instance.VFXPull("BlurOnEffect", trs.position, 0, 5f));
                isBlur = true;
            }
        }
        else
        {
            isBlur = false;
        }
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => blurEffect.SetActive(check), 0.1f);
    }
    public void SetStigma(bool check)
    {
        if (check)
        {
            if (!isStigma)
            {
                //ActionQueueManager.Instance.EnqueueVoidAction(() => VFXObjectPool.Instance.VFXPull("StigmaOnEffect", trs.position, 0, 5f));
                isStigma = true;
            }
        }
        else
        {
            isStigma = false;
        }
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => stigmaEffect.SetActive(check), 0.1f);
    }

    public void SetHide(bool check)
    {
        if (check)
        {
            if (!isHide)
            {
                ActionQueueManager.Instance.EnqueueVoidAction(() => VFXObjectPool.Instance.VFXPull("HideOnEffect", trs.position, 0, 5f));
                isHide = true;
            }
        }
        else
        {
            isHide = false;
        }
        ActionQueueManager.Instance.EnqueueVoidActionAfter(() => hideEffect.SetActive(check), 0.1f);
    }

    
    Sequence tauntSequence;
    public void SetTaunt(bool check)
    {

        if (tauntSequence != null)
        {
            if (tauntSequence.IsPlaying())
            {
                tauntSequence.Kill();
            }
        }
        

        tauntSequence = DOTween.Sequence();
        

        if (check)
        {
            if (!isTaunt)
            {
                isTaunt = true;
                tauntSequence.AppendCallback(() => TauntFrame.SetActive(check));
                tauntSequence.AppendCallback(() => AudioManager.Instance.Play("GetTaunt"));
                tauntSequence.Append(TauntFrame.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f));
            }
            
        }
        else
        {
            if (isTaunt)
            {
                isTaunt = false;
                tauntSequence.AppendCallback(() =>
                {
                    VFXObjectPool.Instance.VFXPull("TauntRemoveEffect", trs.position, 0, 5f);
                });
                tauntSequence.Append(TauntFrame.transform.DOScale(new Vector3(0f, 0f, 0f), 0.2f));
                

                tauntSequence.AppendCallback(() => AudioManager.Instance.Play("LoseTaunt"));
                tauntSequence.AppendCallback(() => TauntFrame.SetActive(check));
            }

            
        }

    }


    public void OnCursor()
    {
        //OrderUp();
    }

    int settedOrder;

    public void Ordering(int input)
    {
        settedOrder = input;
        group.sortingOrder = input;
        canvas.sortingOrder = input;
    }

    public void OrderUp()
    {
        group.sortingOrder = 200;
        canvas.sortingOrder = 200;
    }
    public void OrderDown()
    {
        group.sortingOrder = settedOrder;
        canvas.sortingOrder = settedOrder;
        //group.sortingOrder = -10;
        //canvas.sortingOrder = -10;
    }

    public void Distortion()
    {
        sequence = DOTween.Sequence();
        Coloring();
        sequence.Append(trs.DOShakePosition(0.1f, 0f, 0, 50f, false, false, ShakeRandomnessMode.Harmonic));
        sequence.AppendCallback(() =>
        {
            AudioManager.Instance.Play("StructureDebris");
        });
        sequence.Append(trs.DOShakePosition(0.75f, new Vector3(0.05f, 0, 0), 30, 50f, false, false, ShakeRandomnessMode.Harmonic));
        sequence.AppendCallback(() =>
        {
            AudioManager.Instance.Play("StructureDie");
        });
        sequence.Append(trs.DOShakePosition(0.15f, 0f, 0, 50f, false, false, ShakeRandomnessMode.Harmonic));
        sequence.Append(trs.DOScale(0f, 0.1f));
        sequence.AppendCallback(() =>
        {
            VFXObjectPool.Instance.VFXPull("DieEffect01", trs.position, 0, 5f);
        });
        sequence.AppendCallback(() =>
        {
            SetTaunt(false);
        });

        sequence.AppendCallback( () => trs.gameObject.SetActive(false));
    }

    public void CatchDistortion()
    {
        sequence = DOTween.Sequence();
        //Coloring();

        sequence.AppendCallback(() =>
        {
            //VFXObjectPool.Instance.VFXPull("CoinExplosion01", trs.position, 0, 5f);
        });

        sequence.Append(trs.DOShakePosition(0.1f, 0f, 0, 50f, false, false, ShakeRandomnessMode.Harmonic));
        sequence.AppendCallback(() =>
        {
            AudioManager.Instance.Play("StructureDebris");
        });
        sequence.Append(trs.DOShakePosition(1f, new Vector3(0.05f, 0, 0), 30, 50f, false, false, ShakeRandomnessMode.Harmonic));
        sequence.AppendInterval(0.5f);
        sequence.Append(trs.DOScale(0f, 0.05f));
        sequence.AppendCallback(() =>
        {
            SetTaunt(false);
        });

        sequence.AppendCallback(() =>
        {
            VFXObjectPool.Instance.VFXPull("CatchExplosion", trs.position, 0, 5f);
        });

        sequence.AppendCallback(() => ObjectPool.Instance.damageNumber.Spawn(trs.position, LocalizationManager.GetLocalizedText("Success")).SetColor(Color.white));
        

        Vector3 screenPos = Camera.main.WorldToScreenPoint(trs.position);
        sequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("UITrail", screenPos, CameraOrt.Instance.ResolutionConverter(new Vector3(700f + 960f, 510f + 540f, 0f)), 1.5f));
        sequence.AppendInterval(1.5f);
        sequence.AppendCallback(() => UIEffectManager.Instance.VFXPull("UISparkle", CameraOrt.Instance.ResolutionConverter(new Vector3(700f + 950f, 510f + 530f, 0f)), 1f));

        sequence.AppendCallback(() => trs.gameObject.SetActive(false));

    }

    public void FailDistortion()
    {
        sequence = DOTween.Sequence();
        //Coloring();

        sequence.AppendCallback(() =>
        {
            //VFXObjectPool.Instance.VFXPull("CoinExplosion01", trs.position, 0, 5f);
        });
        sequence.Append(trs.DOShakePosition(0.1f, 0f, 0, 50f, false, false, ShakeRandomnessMode.Harmonic));
        sequence.AppendCallback(() =>
        {
            AudioManager.Instance.Play("StructureDebris");
        });
        sequence.Append(trs.DOShakePosition(1f, new Vector3(0.05f, 0, 0), 30, 50f, false, false, ShakeRandomnessMode.Harmonic));
        sequence.AppendInterval(0.5f);

        sequence.AppendCallback(() =>
        {
            VFXObjectPool.Instance.VFXPull("CatchExplosion", trs.position, 0, 5f);
        });

        sequence.AppendCallback(() => ObjectPool.Instance.damageNumber.Spawn(trs.position, LocalizationManager.GetLocalizedText("Failure")).SetColor(Color.white));

    }



    public void UnDistortion()
    {
        trs.localScale = new Vector3(1f, 1f, 1f);
        UnColor();
    }

    void Coloring()
    {
        foreach (var render in renders)
        {
            //render.DOColor(Color.gray, 0.2f);
            DOTween.To(() => render.material.GetFloat("_RecolorRGBFade"), x => render.material.SetFloat("_RecolorRGBFade", x), 0.8f, 0.2f);

        }
    }
    void UnColor()
    {
        foreach (var render in renders)
        {
            //render.DOColor(Color.gray, 0.2f);
            render.material.SetFloat("_RecolorRGBFade", 0f);
        }
    }

    public void OutLine(bool check)
    {
        Outline.SetActive(check);

    }


}
