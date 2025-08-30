using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;
using DG.Tweening;


[System.Flags]
public enum CellState
{
    none = 0,
    black = 1 << 0,
    green = 1 << 1,// 1
    pink = 1 << 2,
    red = 1 << 3,   // 2
    blue = 1 << 4,  // 4
    purple = 1 << 5, // 8
}



[System.Serializable]
public class CellDeco
{

    UnityEngine.Color currentColor;
    UnityEngine.Color ChoosenColor;

    public UnityEngine.Color color0;
    public UnityEngine.Color color1;
    public UnityEngine.Color color2;
    public UnityEngine.Color color3;
    public UnityEngine.Color color4;
    public UnityEngine.Color color5;
    public UnityEngine.Color color6;
    public UnityEngine.Color color7;

    public CellState state;


    public Material radialGradientMaterial;
    public Renderer render;


    public GameObject decoF;
    public GameObject decoB;
    public GameObject frontMark;
    public GameObject onMark;

    public GameObject selectMark;
    public GameObject meleeDeco;

    public SpriteRenderer emphasizeDeco;
    Color originEmpha;

    public void AwakeSetup()
    {
        radialGradientMaterial = render.material;
        originEmpha = emphasizeDeco.color;
    }


    public bool isBlocked = false;


    public void Update()
    {
        SetColor(state);
        if (!isBlocked)
        {
            FrontMarkOn(isMarked);
        }
    }

    public void SetOffAll()
    {
        SetColor(CellState.none);
        FrontMarkOn(false);
        selectMark.SetActive(false);
        meleeDeco.SetActive(false);
    }


    public void SetSelect(bool check, bool isDirectOrder = false)
    {
        if (!isBlocked || isDirectOrder)
        {
            selectMark.SetActive(check);
        }
    }
    public void SetMelee(bool check, bool isDirectOrder = false)
    {
        if (!isBlocked || isDirectOrder)
        {
            meleeDeco.SetActive(check);
        }
    }


    SpriteRenderer decoI;

    public void SetFB(int row)
    {
        if (row < 2)
        {
            decoF.SetActive(true);
            decoB.SetActive(false);

            decoI = decoF.GetComponent<SpriteRenderer>();
            Color c = decoI.color;
            c.a = 0.12f;
            decoI.color = c;
        }
        else
        {
            decoF.SetActive(false);
            decoB.SetActive(true);

            decoI = decoB.GetComponent<SpriteRenderer>();
            Color c = decoI.color;
            c.a = 0.12f;
            decoI.color = c;
        }
    }

    bool isMarked;
    bool isOn;

    public void FrontMarkOn(bool check)
    {
        frontMark.SetActive(check);
    }
    public void OnMarkOn(bool check)
    {
        onMark.SetActive(check);
        if (decoI != null)
        {
            Color c = decoI.color;
            c.a = check ? 0.5f : 0.2f;
            decoI.color = c;
        }
    }

    Sequence sequence;
    public void Emphasize()
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        
        sequence = DOTween.Sequence();

        sequence.Append(DOTween.ToAlpha(
        () => emphasizeDeco.color,
        x => emphasizeDeco.color = x,
        0.85f,
        0.5f
    ));

        // 알파를 포함한 originEmpha로 서서히 복귀
        sequence.Append(DOTween.To(() => emphasizeDeco.color,
            x => emphasizeDeco.color = x,
            originEmpha,
            0.5f));

    }

    public void SetColor(CellState state)
    {
        
        if (state.HasFlag(CellState.blue) && state.HasFlag(CellState.red))
        {
            // blue와 red가 겹칠 때 혼합 색상 사용
            radialGradientMaterial.SetColor("_Color1", color1);
            radialGradientMaterial.SetColor("_Color2", color4);

            isMarked = false;

        }
        else if (state.HasFlag(CellState.pink) && state.HasFlag(CellState.red))
        {
            radialGradientMaterial.SetColor("_Color1", color1);
            radialGradientMaterial.SetColor("_Color2", color2);

            isMarked = true;

        }
        else
        {
            // 나머지 상태 처리
            if (state.HasFlag(CellState.black))
            {
                radialGradientMaterial.SetColor("_Color1", color0);
                radialGradientMaterial.SetColor("_Color2", color0);

                isMarked = false;
            }
            else if (state.HasFlag(CellState.red))
            {
                radialGradientMaterial.SetColor("_Color1", color1);
                radialGradientMaterial.SetColor("_Color2", color2);

                isMarked = false;
            }
            else if (state.HasFlag(CellState.blue))
            {
                radialGradientMaterial.SetColor("_Color1", color1);
                radialGradientMaterial.SetColor("_Color2", color3);

                isMarked = false;
            }
            else if (state.HasFlag(CellState.pink))
            {
                radialGradientMaterial.SetColor("_Color1", color1);
                radialGradientMaterial.SetColor("_Color2", color6);

                isMarked = true;
            }
            else if (state.HasFlag(CellState.green))
            {
                radialGradientMaterial.SetColor("_Color1", color1);
                radialGradientMaterial.SetColor("_Color2", color5);

                isMarked = false;
            }
            else if (state.HasFlag(CellState.none))
            {
                radialGradientMaterial.SetColor("_Color1", color1);
                radialGradientMaterial.SetColor("_Color2", color0);

                isMarked = false;
            }
        }

        if (isBlocked)
        {
            return;
        }

        if (state.HasFlag(CellState.black))
        {
            OnMarkOn(true);
        }
        else
        {
            OnMarkOn(false);
        }


    }

}
