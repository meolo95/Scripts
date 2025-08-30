using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Rendering;

[System.Serializable]
public class Dissolve
{
    public Renderer[] renders;
    public TextMeshPro[] texts;
    public GameObject glowEffect;
    public ParticleSystem particle;

    public SpriteRenderer outline;

    public GameObject outlineGreen;
    public GameObject outlineYellow;
    public GameObject outlinePurple;


    public void Fade(float dotweenTime, float delay, CardStructure card)
    {
        Sequence sequence = DOTween.Sequence();
        sequence.AppendCallback(() => VFXObjectPool.Instance.VFXPull("DissolveBefore", card.gameObject.transform.position, 0, 5f));
        sequence.AppendInterval(delay);
        sequence.AppendCallback(() => { });
        foreach (var renderer in renders)
        {
            Material material = renderer.material;
            sequence.Join(
                DOTween.To(() => material.GetFloat("_BurnRadius"), x => material.SetFloat("_BurnRadius", x), 6f, dotweenTime)
            );

            sequence.Join(
                DOTween.To(() => material.GetFloat("_SourceGlowDissolveFade"), x => material.SetFloat("_SourceGlowDissolveFade", x), 0f, dotweenTime)
            );
        }
        foreach (var text in texts)
        {
            //sequence.Join(text.DOColor(new Color(text.color.r, text.color.g, text.color.b, 0), dotweenTime / 2)); // 1ÃÊ µ¿¾È
            sequence.Join(text.DOFade(0f, dotweenTime / 2));
        }

        sequence.Insert(delay + dotweenTime / 3, DOTween.To(() => 0, x => VFXObjectPool.Instance.VFXPull("DessolveEffect", card.gameObject.transform.position, 0, 5f), 0, 0));
        sequence.AppendCallback(() => 
        {
            foreach (var text in texts)
            {
                text.gameObject.SetActive(false);
            }
        });

    }

    public void FadeBack()
    {
        foreach (var renderer in renders)
        {
            Material material = renderer.material;
            material.SetFloat("_BurnRadius", -3f);
            material.SetFloat("_SourceGlowDissolveFade", 15f);
        }
        foreach (var text in texts)
        {
            //text.DOColor(new Color(text.color.r, text.color.g, text.color.b, 1), 0f);
            text.DOFade(1f, 0f);

            text.gameObject.SetActive(true);
        }
    }

    public void Brightness(bool possible)
    {
        foreach (var renderer in renders)
        {
            Material material = renderer.material; 
            if (possible)
            {
                material.SetFloat("_Brightness", 1f);
            }
            else
            {
                material.SetFloat("_Brightness", 0.4f);
            }
        }

    }

    public void OutLinedPurple()
    {
        outlinePurple.SetActive(true);
        outlineGreen.SetActive(false);
        outlineYellow.SetActive(false);
    }



    public void OutLined(bool possible, bool effective)
    {
        //Glow(possible, effective);
        Material material = renders[0].material;
        //Material material2 = renders[2].material;
        outlinePurple.SetActive(false);

        if (possible)
        {


            if (effective)
            {
                outlineYellow.SetActive(true);
                outlineGreen.SetActive(false);
            }
            else
            {
                outlineYellow.SetActive(false);
                outlineGreen.SetActive(true);
            }
        }
        else
        {

            outlineGreen.SetActive(false);
            outlineYellow.SetActive(false);
        }


    }

    


    public void Glow(bool possible, bool effective)
    {
        if (glowEffect.activeSelf == possible)
        {

        }
        else
        {
            glowEffect.SetActive(possible);
        }

        var main = particle.main;

        if (effective)
        {
            main.startColor = new Color(0.945f, 0.945f, 0f);
        }
        else
        {
            main.startColor = new Color(0.02f, 0.945f, 0f);
        }
    }
}
