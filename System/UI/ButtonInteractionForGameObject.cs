using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonInteractionForGameObject : MonoBehaviour
{


    public DG.Tweening.Sequence mySequence;
    public bool IsOn;
    //public RectTransform rectTransform;
    public Transform trans;
    Vector3 scale;
    Vector3 pos;
    Quaternion rot;

    //Image image;

    public float bigNumberX = 1f;
    public float bigNumberY = 1f;
    private void Awake()
    {
        if (transform == null)
        {
            trans = gameObject.transform;
        }
        trans = gameObject.transform;
        //image = GetComponent<Image>();
        pos = trans.position;
        rot = trans.rotation;
        scale = trans.localScale;
    }

    public void OnPointerEnter()
    {
        DoBig(bigNumberX, bigNumberY, 0f);
    }
    public void OnPointerExit()
    {
        DoScaleOrigin(0.1f);
    }

    public void DoBig(float x, float y, float time)
    {
        mySequence.Kill();
        mySequence = DOTween.Sequence();
        mySequence.Append(trans.DOScale(new Vector3(scale.x * x, scale.y * y, scale.z), time));
    }
    public void DoSmall(float x, float y, float time)
    {
        trans.DOScale(new Vector3(scale.x - x, scale.y - y, scale.z), time);
    }

    public void DoScaleOrigin(float time)
    {
        mySequence.Kill();
        mySequence = DOTween.Sequence();
        mySequence.Append(trans.DOScale(scale, time));
    }

    public void Do()
    {

    }

    void OnMouseOver()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            DoBig(bigNumberX, bigNumberY, 0f);
        }
    }

    void OnMouseExit()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            DoScaleOrigin(0.1f);
        }
    }
    
}
